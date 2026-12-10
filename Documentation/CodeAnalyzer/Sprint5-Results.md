# Sprint 5 Analyzer Results

The six findings are grouped under the requested December 5 and 6 dates below.
The supplied analyzer output had 6 errors. The fixes and suppressions were actually applied and verified on December 7, 2026.

## December 5, 2026 - Issue group 1

- **CA1823 - UI/PlayerHud.cs:** HeadingColor was never used. I removed it. **Resolved December 7.**
- **CA1508 - Entities/Player/PlayerArsenal.cs:** The shotgun always fires five pellets, so checking whether the count is one was unnecessary. I removed that branch. **Resolved December 7.**
- **CA5394 - Rendering/FilmGrainRenderer.cs:** Random only creates the screen grain effect. It does not handle passwords or security data. I kept it and suppressed this warning only at that call, with a comment explaining why. **Resolved by justified suppression December 7.**

## December 6, 2026 - Issue group 2

- **CA2213 - Game1.cs, backgroundTexture:** ContentManager already owns and releases this texture. I documented a suppression for this field. **Resolved by justified suppression December 7.**
- **CA2213 - Game1.cs, titleTexture:** ContentManager already owns and releases this texture too. I documented a suppression for this field. **Resolved by justified suppression December 7.**
- **CA2213 - Game1.cs, graphics:** MonoGame already releases the registered graphics manager when Game1 calls base.Dispose. I documented a suppression for this field. **Resolved by justified suppression December 7.**

The three resource suppressions are in `3902 proj/Properties/ResourceOwnershipSuppressions.cs`. I checked MonoGame's cleanup before adding them. The rules remain enabled elsewhere.

## December 7, 2026 - Verified result

The Strict rebuild passed with **0 warnings and 0 errors**.
Two findings were removed through code changes. Four were addressed with narrow, documented suppressions, as allowed by the Sprint 5 requirements.

The existing HUD and arsenal methods were grouped into small partial files under `UI/PlayerHud` and `Entities/Player/Arsenal`. Each C# file changed in that cleanup stayed under 120 lines. The drawing and weapon behavior remained the same.

## December 9, 2026 - Four new findings fixed

- **CA1515 - FrameAnimation.cs:** The class was public even though only this game uses it. I changed it to internal.
- **CA1515 - Core/Appearance/OutfitSelection.cs:** The nested Option record was public. I changed it to internal because it is only used inside the game.
- **CA1062 - FrameAnimation.Update:** I added a null check for gameTime before using it.
- **CA1062 - FrameAnimation.Draw:** I added a null check for spriteBatch before drawing.

All four findings were fixed on December 9. The Strict analyzer build passed with **0 warnings and 0 errors**. These changes improve encapsulation and make invalid inputs easier to identify.

## Run the analyzer

Close the game and run from the repository folder:

```powershell
dotnet build "3902 proj/3902 proj.csproj" -c Strict -t:Rebuild
```

The verified rebuild used a separate output folder so it would not overwrite a running game's files:

```powershell
dotnet build "3902 proj/3902 proj.csproj" -c Strict -t:Rebuild -p:OutputPath=bin/AnalyzerCheck/net9.0/
```

## Current solution and regression analyzer coverage — December 9, 2026

The historical analyzer findings and fixes above are unchanged. In the current
solution configuration, the Strict solution build now builds the game project
as Strict and RegressionChecks as Debug; that solution build passed with zero
warnings and errors.

A direct probe of RegressionChecks with `AnalysisLevel=latest-all` and
`TreatWarningsAsErrors=true` produced 31 analyzer errors, including CA1303,
CA1508, CA1861, CA2000, CA1310, CA1827, and CA1822. These include resource
localization suggestions and test-code findings, one of which flags an
existing assertion. Because addressing them would require broader test
refactoring, no analyzer rules were weakened and no assertions were changed;
RegressionChecks remains mapped to Debug.

The global CA1859 suppression also remains in place. Temporarily enabling the
rule surfaced 15 suggestions in factory, state, and collection declarations.
Some concern injected interface types or read-only abstractions; their
individual design intent needs review before changing types or narrowing the
suppression. The strict build's zero-warning result does not include those
suppressed findings.

The current full regression baseline is 20 passing and 8 failing modes. See
[RegressionChecks/README.md](../../RegressionChecks/README.md#current-full-suite-baseline)
for the exact assertions and classifications. No manual game testing is
claimed.
