# Web studio, second wave of elements (in progress)

Not built into the site or the app yet. The project site's build does not read this folder.

- `catalog.js`: the full site catalogue with the 55 new elements appended (92 in all, ten groups). It replaces
  `site/src/studio/catalog.js` once the generator renders every new element.
- `widget-assets.js`: the stylesheet and script the new elements need in the generated site.

Still to do, in order:

1. Render every new element in `site/src/studio/generator.js` and append `WIDGETS_CSS` and `WIDGETS_JS` to the
   generated stylesheet and script.
2. Write `scripts/gen-widget-assets.mjs` to produce `SiteGenerator.WidgetAssets.cs` from `widget-assets.js`, and port
   the catalogue and renderers to `ElementCatalog` and `SiteGenerator` in the app, so `scripts/studio-parity.mjs` keeps
   passing.
3. Draw each new element on the app's canvas, and add Cantonese for every new label and setting.
4. Set `window.MT_EDITOR` in the site canvas so timers and network checks stay off while editing.

The design is board 8 in `design/web-studio/Library2.dc.html`.
