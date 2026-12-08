# Coverage, pages B

Every inventory id that IA.md assigns to Servers and AI, Automation, and Settings and help, and the one place it is drawn. Each id appears exactly once across the three desktop boards as a `data-inv` attribute; the narrow boards carry none, because they repeat cards already counted here.

The check: a script reads the IA.md coverage rows for these three groups, counts every `data-inv` in the three desktop boards, and fails when an id is missing, drawn twice, or present on a narrow board. Last result: 73 ids in IA.md, 73 drawn, every id exactly once.

To open a place on the board, set the sub-page Tweak and the section Tweak, or use the URL query shown (for example `?sub=minecraft&sec=1`).

## Servers and AI (22 ids, ServersPages.dc.html)

| Id | Sub-page | Section | Query |
| --- | --- | --- | --- |
| `minecraft.servers` | Minecraft | Servers | `sub=minecraft&sec=0` |
| `minecraft.create` | Minecraft | Servers | `sub=minecraft&sec=0` |
| `minecraft.overview` | Minecraft | Running | `sub=minecraft&sec=1` |
| `minecraft.console` | Minecraft | Running | `sub=minecraft&sec=1` |
| `minecraft.commands` | Minecraft | Running | `sub=minecraft&sec=1` |
| `minecraft.players` | Minecraft | Players | `sub=minecraft&sec=2` |
| `minecraft.settings` | Minecraft | World | `sub=minecraft&sec=3` |
| `minecraft.worlds` | Minecraft | World | `sub=minecraft&sec=3` |
| `minecraft.plugins` | Minecraft | World | `sub=minecraft&sec=3` |
| `minecraft.backups` | Minecraft | Care | `sub=minecraft&sec=4` |
| `minecraft.schedules` | Minecraft | Care | `sub=minecraft&sec=4` |
| `minecraft.bedrock` | Minecraft | Servers | `sub=minecraft&sec=0` |
| `ollama.hero` | Local AI | Models | `sub=models&sec=0` |
| `ollama.installed` | Local AI | Models | `sub=models&sec=0` |
| `ollama.pull` | Local AI | Models | `sub=models&sec=0` |
| `ollama.catalogue` | Local AI | Catalogue | `sub=models&sec=1` |
| `ollama.cart` | Local AI | Catalogue | `sub=models&sec=1` |
| `ollama.details` | Local AI | Catalogue | `sub=models&sec=1` |
| `ollama.loaded` | Local AI | Models | `sub=models&sec=0` |
| `ollama.chat` | Local AI | Chat | `sub=models&sec=2` |
| `ollama.scope` | Local AI | Troubleshoot | `sub=models&sec=3` |
| `ollama.troubleshooter` | Local AI | Troubleshoot | `sub=models&sec=3` |

## Automation (11 ids, AutomationPages.dc.html)

| Id | Sub-page | Section | Query |
| --- | --- | --- | --- |
| `shortcuts.push` | Shortcuts and scripts | Shortcuts | `sub=shortcuts&sec=0` |
| `shortcuts.list` | Shortcuts and scripts | Shortcuts | `sub=shortcuts&sec=0` |
| `shortcuts.guide` | Shortcuts and scripts | Shortcuts | `sub=shortcuts&sec=0` |
| `shortcuts.editor` | Shortcuts and scripts | Editor | `sub=shortcuts&sec=1` |
| `game.suppress` | Game mode | one page | `sub=game` |
| `game.watched` | Game mode | one page | `sub=game` |
| `tools.publish` | Code and GitHub | Publish | `sub=code&sec=0` |
| `tools.clone` | Code and GitHub | Clone | `sub=code&sec=1` |
| `tools.editor` | Code and GitHub | Editor | `sub=code&sec=2` |
| `modes.schedule` | Schedules | one page | `sub=schedules` |
| `modes.settingsfile` | Schedules | one page | `sub=schedules` |

## Settings and help (40 ids, SettingsPages.dc.html)

| Id | Sub-page | Section | Query |
| --- | --- | --- | --- |
| `safety.locks` | Safety and locks | Locks | `sub=safety&sec=0` |
| `safety.authenticator` | Safety and locks | Authenticator | `sub=safety&sec=1` |
| `safety.tickets` | Safety and locks | Tickets and history | `sub=safety&sec=2` |
| `safety.history` | Safety and locks | Tickets and history | `sub=safety&sec=2` |
| `service.background` | Service | one page | `sub=service` |
| `service.actions` | Service | one page | `sub=service` |
| `service.commandline` | Service | one page | `sub=service` |
| `service.wording` | Language and voice | one page | `sub=language` |
| `service.uninstall` | Service | one page | `sub=service` |
| `appearance.looks` | Appearance | Look | `sub=appearance&sec=0` |
| `appearance.preview` | Appearance | Look | `sub=appearance&sec=0` |
| `appearance.makealook` | Appearance | Look | `sub=appearance&sec=0` |
| `appearance.theme` | Appearance | Theme and size | `sub=appearance&sec=1` |
| `appearance.size` | Appearance | Theme and size | `sub=appearance&sec=1` |
| `appearance.tabdock` | Appearance | Theme and size | `sub=appearance&sec=1` |
| `appearance.name` | Appearance | Name and logo | `sub=appearance&sec=2` |
| `appearance.logo` | Appearance | Name and logo | `sub=appearance&sec=2` |
| `appearance.reset` | Appearance | Reset | `sub=appearance&sec=3` |
| `language.language` | Language and voice | one page | `sub=language` |
| `language.humour` | Language and voice | one page | `sub=language` |
| `language.narrator` | Language and voice | one page | `sub=language` |
| `modes.school` | Modes | one page | `sub=modes` |
| `modes.adhd` | Modes | one page | `sub=modes` |
| `modes.dimsum` | Modes | one page | `sub=modes` |
| `modes.cleanmess` | Modes | one page | `sub=modes` |
| `records.notifications` | Records and exports | Notifications | `sub=records&sec=0` |
| `records.settingshistory` | Records and exports | History | `sub=records&sec=1` |
| `records.localhistory` | Records and exports | History | `sub=records&sec=1` |
| `records.actions` | Records and exports | History | `sub=records&sec=1` |
| `records.exports` | Records and exports | Exports | `sub=records&sec=2` |
| `records.exportall` | Records and exports | Exports | `sub=records&sec=2` |
| `records.changelog` | Records and exports | Changelog | `sub=records&sec=3` |
| `help.search` | Help | one page | `sub=help` |
| `help.tasks` | Help | one page | `sub=help` |
| `help.topics` | Help | one page | `sub=help` |
| `help.article` | Help | one page | `sub=help` |
| `about.updates` | About and updates | one page | `sub=about` |
| `about.comingsoon` | About and updates | one page | `sub=about` |
| `about.where` | About and updates | one page | `sub=about` |
| `about.privacy` | About and updates | one page | `sub=about` |

