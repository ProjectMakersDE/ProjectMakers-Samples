# Week Racer | Unity 6000.7.0f1

## First run
Unzip the project. In Unity Hub add the WeekRacer folder, use the built-in renderer, open a new empty scene and press Play. Focus the Game view in 16:9. Use Input Manager (Old) or Both. The sample creates its own camera and interface at runtime.

- Space starts a lap. Press Space again between 4.000 and 4.800 seconds. Try to beat Rio at 4.180 s. Shorter times win. The green button works too.
- 2 opens last week. 1 returns to the current week and refreshes the results. R clears your local best.
- Practice uses fixed example opponents. Last week has its own sample times. No account or SDK required.

## Try a weekly competition with friends
1. Use your own test project at https://horizon.pm/register. Create a named leaderboard with the key `sprint`, ascending order (ASC), best score (BEST), weekly, Tuesday 00:00 UTC. Use direct submissions for this experiment. Keep validated submissions off. For prizes, verify runs on a trusted server.
2. In Package Manager add the Git URL https://github.com/ProjectMakersDE/horizOn-SDK-Unity.git#v1.19.0. Download your configuration in SDK Settings. Use Window > horizOn > Config Importer. Keep credentials and config files out of shared copies.
3. Add HORIZON_LIVE to Player > Scripting Define Symbols and apply. Enter Play and press L once to connect. The game signs in a guest if needed. Check for LIVE STANDINGS. Each new valid lap now writes milliseconds to your board. The guest and times persist on the service.
4. Press 1 after the boundary. With no new submissions, expect an empty list. Press 2 to read the previous results. Before the first rollover, expect “No previous week yet”. A read failure is a separate error. The live test shown in the article used three separate guest accounts and automated stop inputs. Your board starts with your own data.
5. Exit Play to leave online mode. Remove the define before removing the SDK, or open a fresh copy.

## Reuse
WeekRacer.cs handles timing, submission and serialized reads. PitWall.cs creates the HUD, drives the car and renders the top three. Copy the leaderboard logic into your own game rather than the automatic scene bootstrap, which disables existing cameras. Use stable user IDs when adapting the sample's name highlight to games with duplicate display names. The Barlow typefaces include their OFL license in Assets/Resources/Race.
