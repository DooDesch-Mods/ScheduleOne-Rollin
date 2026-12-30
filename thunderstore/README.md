# Rollin - Tuned Wheelchairs for Schedule I

> 🛟 **Need help or found a bug?** Get support at [support.doodesch.de/rollin](https://support.doodesch.de/rollin).

📖 **Documentation:** [docs.doodesch.de/mods/rollin/](https://docs.doodesch.de/mods/rollin/)

> ⚠️ **A required mod is missing on Thunderstore?** Thunderstore sometimes takes one of my library mods off its listing, and then r2modman and Gale can't install it. Get it from Nexus Mods or GitHub instead and put the DLL into the `Mods` folder of your profile. Stuck? Ask in the [Discord](https://mods.doodesch.de).
>
> - **Chassis:** [Nexus Mods](https://www.nexusmods.com/schedule1/mods/2918) · [GitHub](https://github.com/DooDesch-Mods/ScheduleOne-Chassis/releases/latest)

> 🕕 **Updates on Thunderstore:** To avoid flooding Thunderstore with small releases, I upload there at most once a day, so it can be a bit behind. If you want the newest version right away, get it from [GitHub](https://github.com/DooDesch-Mods/ScheduleOne-Rollin/releases/latest).

> Sit down in any wheelchair in Hyland Point and roll. A friend can grab the handles and push. Then strap a jerry can
> rocket to the back, park a garden gnome between your legs, and honk La Cucaracha at the police.

![Version](https://img.shields.io/badge/version-1.2.1-blue)
![Game](https://img.shields.io/badge/game-Schedule%20I-purple)
![MelonLoader](https://img.shields.io/badge/MelonLoader-0.7.3+-green)
![Needs Chassis](https://img.shields.io/badge/needs-Chassis-orange)
[![Discord](https://mods.doodesch.de/img/badge.svg)](https://mods.doodesch.de) [![Polyfill](https://polyfill.doomods.com/badge/rollin.svg)](https://polyfill.doomods.com/mod/rollin)

[![MLVScan Rollin.dll](https://mlvscan.com/attestations/att_la66MYZAx06aOq0nBh4a6qFk/badge.svg)](https://mlvscan.com/attestations/att_la66MYZAx06aOq0nBh4a6qFk)

![Rollin](https://raw.githubusercontent.com/DooDesch-Mods/ScheduleOne-Rollin/main/docs/img/header.jpg)

## Features

- Every wheelchair standing around the map gets a **Sit** prompt. Sit down and drive it with W, A, S and D; your hands
  turn the push rims.
- A second player can walk up behind an occupied chair and press **Push**. The pusher steers and pushes with their own
  movement keys, and the rider can still roll along. Press Interact again to let go.
- Hold **Shift** (the game's sprint key) to sprint. Each push costs stamina, like on the skateboard.
- Fit the Jerry Can Rocket and hold **Left Ctrl** for nitro: flames shoot out of the tailpipes. The tank refills by
  itself.
- Speeds, nitro duration and the nitro key are in MelonPreferences (`SpeedNormal`, `SpeedSprint`, `SpeedNitro`,
  `NitroSeconds`, `NitroRechargeSeconds`, `NitroKey`).
- Press **R** while you sit in a chair for the tuning menu (`GarageKey` in MelonPreferences). W and S pick a row, A and D change it. Tuning is free.
- Everything is synced in co-op: who sits, who pushes, and every part on every chair. The host keeps each chair's
  tuning with the save.
- Get up and the chair is a normal prop again. Sit down in it later and its tuning is back.

![Nitro: blue flames out of the twin tailpipes](https://raw.githubusercontent.com/DooDesch-Mods/ScheduleOne-Rollin/main/docs/img/nitro.jpg)

![A tuned wheelchair from behind: jerry can rocket, twin tailpipes, umbrella and lightbar](https://raw.githubusercontent.com/DooDesch-Mods/ScheduleOne-Rollin/main/docs/img/tuned.jpg)

![Rolling across a basketball court](https://raw.githubusercontent.com/DooDesch-Mods/ScheduleOne-Rollin/main/docs/img/driving.jpg)

![A second build in hot pink with a gnome hat and muscle rims](https://raw.githubusercontent.com/DooDesch-Mods/ScheduleOne-Rollin/main/docs/img/build2.jpg)

## Tuning

![The Rollin garage menu](https://raw.githubusercontent.com/DooDesch-Mods/ScheduleOne-Rollin/main/docs/img/garage.jpg)

| Slot | Parts |
|---|---|
| Paint, Trim Paint | Hot Pink, Toxic Lime, Gold, Chrome, Matte Black, Candy Red, Baby Blue, Royal Purple, Hospital Green |
| Neon | Pink, Cyan, Green, Red, Purple, White |
| Horn | Clown Horn, Rubber Duck, Freight Train, Charge!, La Cucaracha, Bicycle Horn |
| Spoiler | Handle Wing |
| Booster | Jerry Can Rocket (nitro on Left Ctrl, flames from the tailpipes) |
| Exhaust | Twin Tailpipes (they smoke while you ride) |
| Rims | Sports Rims, Muscle Rims |
| Hat | Gnome Hat (it sits on the rider's head) |
| Mascot | Garden Gnome (it sits between the rider's legs) |
| Roof | Sun Umbrella |
| Lights | Police Lightbar |
| Audio | Armrest Radio |
| Cargo | Moving Box |
| Engine | Caffeine Drip, Lawnmower Swap, Jet Turbine, Illegal Rocket |
| Brakes | Heel Drag Pads, Anchor Brakes |
| Suspension | Slammed, Monster Lift |
| Tyres | Buttered Tyres (drift), Velcro Tyres (grip) |
| Steering | Shopping Cart Steering |
| Weight | Carbon Fibre Cushion, Lead Underpants |

## Requirements

- [MelonLoader](https://melonwiki.xyz/) 0.7.3 or newer
- [Chassis](https://github.com/DooDesch-Mods/ScheduleOne-Chassis) 1.15.1 or newer, the vehicle framework Rollin is built on.
  Without Rollin, Chassis leaves the wheelchairs as props.

## Installation

1. Install MelonLoader and Chassis.
2. Install Rollin with your mod manager, or put `Rollin.dll` into the game's `Mods` folder.
3. In co-op, every player needs Rollin.

## For mod authors

Rollin uses only the public Chassis API: a vehicle profile for the seat and the handles, `PoseAsPusher` for the
pusher's body, and `RegisterTuningPart` for every part. It is a working example of a modded vehicle with its own
tuning parts. The Debug build adds the console command `rollin` (`rollin help` lists everything).

## Community

[![DooDesch Mods on Discord](https://mods.doodesch.de/img/card.svg)](https://mods.doodesch.de)

Join the DooDesch Mods Discord: update pings, polls on what comes next, and playtests of new mods.

## Credits

The tuning parts are built from the game's own models. The sounds are CC0, by Kenney and AntumDeluge.
Sources are listed in [CREDITS.md](https://github.com/DooDesch-Mods/ScheduleOne-Rollin/blob/main/CREDITS.md).

## License

See [LICENSE.md](https://github.com/DooDesch-Mods/ScheduleOne-Rollin/blob/main/LICENSE.md).

This mod is written with help from generative AI tools (Anthropic Claude, OpenAI Codex).

If you have fun with it, a like on the [Thunderstore page](https://thunderstore.io/c/schedule-i/p/DooDesch/Rollin/) really helps other people find it (thumbs up next to Download, you need to be logged in) - ty either way, and lemme know if anything breaks or you've got ideas
