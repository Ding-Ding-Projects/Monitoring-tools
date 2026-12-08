package main

import (
	"context"
	"encoding/json"
	"net"
	"net/http"
	"net/http/httptest"
	"os"
	"path/filepath"
	"strconv"
	"strings"
	"testing"
	"time"
)

// fakeTailscale writes a stand-in for the tailscale command line that keeps its state in dir:
// status prints status.json, up asks for a browser sign-in and waits for "joined" or "fail", logout logs out.
func fakeTailscale(t *testing.T, dir string) string {
	t.Helper()
	script := `#!/bin/sh
D="` + dir + `"
shift # --socket=...
case "$1" in
status)
  cat "$D/status.json"
  grep -q '"Running"' "$D/status.json" || exit 1 ;;
up)
  echo "$@" > "$D/up-args"
  printf '{"BackendState":"NeedsLogin","AuthURL":"https://login.tailscale.com/a/abc123"}' > "$D/status.json"
  echo '{'
  echo '  "AuthURL": "https://login.tailscale.com/a/abc123"'
  echo '}'
  while :; do
    if [ -f "$D/joined" ]; then
      printf '{"BackendState":"Running","CurrentTailnet":{"Name":"example.ts.net"},"Self":{"TailscaleIPs":["127.0.0.1"],"DNSName":"box.example.ts.net."}}' > "$D/status.json"
      exit 0
    fi
    if [ -f "$D/fail" ]; then echo "backend error: sign-in was refused" >&2; exit 1; fi
    sleep 0.05
  done ;;
logout)
  printf '{"BackendState":"NeedsLogin","AuthURL":""}' > "$D/status.json" ;;
esac
`
	p := filepath.Join(dir, "tailscale")
	if err := os.WriteFile(p, []byte(script), 0o755); err != nil {
		t.Fatal(err)
	}
	if err := os.WriteFile(filepath.Join(dir, "status.json"), []byte(`{"BackendState":"NeedsLogin","AuthURL":""}`), 0o644); err != nil {
		t.Fatal(err)
	}
	return p
}

func newTest(t *testing.T, appPort int) (*Server, string) {
	dir := t.TempDir()
	cfg := Config{AppName: "Harbour <Café>", AppPort: appPort, LoginPort: 8099, Socket: "/tmp/ts.sock", Hostname: "harbour-cafe", Tailscale: fakeTailscale(t, dir)}
	return NewServer(cfg), dir
}

func get(t *testing.T, h http.Handler, path, remote string) *httptest.ResponseRecorder {
	r := httptest.NewRequest(http.MethodGet, path, nil)
	r.RemoteAddr = remote
	r.Host = "192.168.1.77:8099"
	w := httptest.NewRecorder()
	h.ServeHTTP(w, r)
	return w
}

func post(t *testing.T, h http.Handler, path string, header bool, origin string) *httptest.ResponseRecorder {
	r := httptest.NewRequest(http.MethodPost, path, nil)
	r.RemoteAddr = "192.168.1.20:51000"
	r.Host = "192.168.1.77:8099"
	if header {
		r.Header.Set("X-Sign-In-Page", "1")
	}
	if origin != "" {
		r.Header.Set("Origin", origin)
	}
	w := httptest.NewRecorder()
	h.ServeHTTP(w, r)
	return w
}

func state(t *testing.T, h http.Handler) State {
	w := get(t, h, "/api/state", "192.168.1.20:51000")
	var st State
	if err := json.Unmarshal(w.Body.Bytes(), &st); err != nil {
		t.Fatalf("state: %v: %s", err, w.Body.String())
	}
	return st
}

func waitFor(t *testing.T, h http.Handler, stage string) State {
	t.Helper()
	deadline := time.Now().Add(5 * time.Second)
	for {
		st := state(t, h)
		if st.Stage == stage {
			return st
		}
		if time.Now().After(deadline) {
			t.Fatalf("stage %q never came; last %+v", stage, st)
		}
		time.Sleep(50 * time.Millisecond)
	}
}

func TestOnlyLocalNetworkAndTailnetAreAnswered(t *testing.T) {
	s, _ := newTest(t, 8080)
	h := s.Handler()
	for _, ok := range []string{"127.0.0.1:1", "192.168.1.20:1", "10.0.0.5:1", "172.16.3.4:1", "100.101.102.103:1", "[fe80::1]:1", "[fd00::5]:1", "[::1]:1"} {
		if c := get(t, h, "/health", ok).Code; c != 200 {
			t.Errorf("%s got %d", ok, c)
		}
	}
	for _, bad := range []string{"8.8.8.8:1", "203.0.113.9:1", "[2001:db8::1]:1", "garbage"} {
		if c := get(t, h, "/", bad).Code; c != http.StatusForbidden {
			t.Errorf("%s got %d, want 403", bad, c)
		}
	}
}

func TestChangesNeedThePageHeaderAndSameOrigin(t *testing.T) {
	s, dir := newTest(t, 8080)
	h := s.Handler()
	if c := post(t, h, "/api/start", false, "").Code; c != http.StatusForbidden {
		t.Fatalf("start without the header: %d", c)
	}
	if c := post(t, h, "/api/start", true, "http://evil.example").Code; c != http.StatusForbidden {
		t.Fatalf("start from another origin: %d", c)
	}
	if _, err := os.Stat(filepath.Join(dir, "up-args")); err == nil {
		t.Fatal("a refused request started a sign-in")
	}
	r := httptest.NewRequest(http.MethodGet, "/api/start", nil)
	r.RemoteAddr = "192.168.1.20:1"
	w := httptest.NewRecorder()
	h.ServeHTTP(w, r)
	if w.Code != http.StatusMethodNotAllowed {
		t.Fatalf("GET start: %d", w.Code)
	}
}

func TestPageNamesTheAppSafelyAndLocksDown(t *testing.T) {
	s, _ := newTest(t, 8080)
	w := get(t, s.Handler(), "/", "192.168.1.20:1")
	body := w.Body.String()
	if !strings.Contains(body, "Harbour &lt;Café&gt;") || strings.Contains(body, "Harbour <Café>") {
		t.Fatal("the app name is not escaped")
	}
	if !strings.Contains(body, "port 8099") || !strings.Contains(body, "port 8080") {
		t.Fatal("the ports are not shown")
	}
	if strings.Contains(body, "{{") {
		t.Fatal("a placeholder was left in the page")
	}
	csp := w.Header().Get("Content-Security-Policy")
	if !strings.Contains(csp, "frame-ancestors 'none'") || strings.Contains(csp, "script-src 'self' 'unsafe-inline'") {
		t.Fatalf("content security policy: %s", csp)
	}
	if js := get(t, s.Handler(), "/app.js", "192.168.1.20:1"); js.Code != 200 || !strings.Contains(js.Header().Get("Content-Type"), "javascript") {
		t.Fatal("the script is not served")
	}
}

func TestSignInWaitsShowsTheLinkThenJoinsWithVerifiedLinks(t *testing.T) {
	app := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) { w.Write([]byte("app")) }))
	defer app.Close()
	_, p, _ := net.SplitHostPort(strings.TrimPrefix(app.URL, "http://"))
	appPort, _ := strconv.Atoi(p)
	s, dir := newTest(t, appPort)
	h := s.Handler()

	if st := state(t, h); st.Stage != "ready" {
		t.Fatalf("logged out should be ready, got %+v", st)
	}
	if c := post(t, h, "/api/start", true, "http://192.168.1.77:8099").Code; c != http.StatusNoContent {
		t.Fatalf("start: %d", c)
	}
	st := waitFor(t, h, "waiting")
	deadline := time.Now().Add(3 * time.Second)
	for st.AuthURL == "" && time.Now().Before(deadline) {
		time.Sleep(50 * time.Millisecond)
		st = state(t, h)
	}
	if st.AuthURL != "https://login.tailscale.com/a/abc123" {
		t.Fatalf("sign-in link: %q", st.AuthURL)
	}
	args, _ := os.ReadFile(filepath.Join(dir, "up-args"))
	for _, need := range []string{"up", "--json", "--accept-dns=false", "--hostname=harbour-cafe"} {
		if !strings.Contains(string(args), need) {
			t.Fatalf("tailscale up was not given %s: %s", need, args)
		}
	}
	for _, never := range []string{"auth-key", "authkey", "funnel", "serve"} {
		if strings.Contains(strings.ToLower(string(args)), never) {
			t.Fatalf("tailscale up was given %s", never)
		}
	}

	os.WriteFile(filepath.Join(dir, "joined"), nil, 0o644)
	st = waitFor(t, h, "joined")
	if st.Tailnet != "example.ts.net" || st.Address != "127.0.0.1" {
		t.Fatalf("joined facts: %+v", st)
	}
	if len(st.Links) != 1 || st.Links[0].URL != "http://127.0.0.1:"+p+"/" {
		t.Fatalf("only the address that answered should be listed: %+v", st.Links)
	}

	if c := post(t, h, "/api/signout", true, "").Code; c != http.StatusNoContent {
		t.Fatalf("sign out: %d", c)
	}
	if st := waitFor(t, h, "ready"); st.Tailnet != "" {
		t.Fatalf("after sign out: %+v", st)
	}
}

func TestALinkThatDoesNotAnswerIsNotListed(t *testing.T) {
	l, _ := net.Listen("tcp", "127.0.0.1:0")
	_, p, _ := net.SplitHostPort(l.Addr().String())
	l.Close()
	appPort, _ := strconv.Atoi(p)
	s, dir := newTest(t, appPort)
	os.WriteFile(filepath.Join(dir, "status.json"), []byte(`{"BackendState":"Running","CurrentTailnet":{"Name":"example.ts.net"},"Self":{"TailscaleIPs":["127.0.0.1"]}}`), 0o644)
	st := s.State(context.Background(), "192.168.1.77:8099")
	if st.Stage != "joined" || len(st.Links) != 0 {
		t.Fatalf("a closed port was listed: %+v", st)
	}
}

func TestAFailedSignInSaysWhyAndCanBeCancelled(t *testing.T) {
	s, dir := newTest(t, 8080)
	h := s.Handler()
	post(t, h, "/api/start", true, "")
	waitFor(t, h, "waiting")
	os.WriteFile(filepath.Join(dir, "fail"), nil, 0o644)
	st := waitFor(t, h, "failed")
	if !strings.Contains(st.Reason, "sign-in was refused") {
		t.Fatalf("reason: %q", st.Reason)
	}
	post(t, h, "/api/cancel", true, "")
	os.WriteFile(filepath.Join(dir, "status.json"), []byte(`{"BackendState":"NeedsLogin","AuthURL":""}`), 0o644)
	if st := state(t, h); st.Stage != "ready" {
		t.Fatalf("after cancel: %+v", st)
	}
}

func TestOnlyTailscalesHttpsLinkIsEverShown(t *testing.T) {
	s, dir := newTest(t, 8080)
	os.WriteFile(filepath.Join(dir, "status.json"), []byte(`{"BackendState":"NeedsLogin","AuthURL":"javascript:alert(1)"}`), 0o644)
	if st := s.State(context.Background(), ""); st.AuthURL != "" {
		t.Fatalf("a non-https link was passed on: %q", st.AuthURL)
	}
}

func TestConfigRefusesTheAppsOwnPortAndBadValues(t *testing.T) {
	for _, env := range []map[string]string{
		{"APP_NAME": "", "APP_PORT": "8080"},
		{"APP_NAME": "x", "APP_PORT": "0"},
		{"APP_NAME": "x", "APP_PORT": "8080", "LOGIN_PORT": "8080"},
		{"APP_NAME": "x", "APP_PORT": "8080", "LOGIN_PORT": "99999"},
	} {
		for _, k := range []string{"APP_NAME", "APP_PORT", "LOGIN_PORT"} {
			t.Setenv(k, env[k])
		}
		if _, err := configFromEnv(); err == nil {
			t.Errorf("accepted %v", env)
		}
	}
	t.Setenv("APP_NAME", "Harbour")
	t.Setenv("APP_PORT", "8080")
	t.Setenv("LOGIN_PORT", "")
	c, err := configFromEnv()
	if err != nil || c.LoginPort != 8099 {
		t.Fatalf("defaults: %+v %v", c, err)
	}
}
