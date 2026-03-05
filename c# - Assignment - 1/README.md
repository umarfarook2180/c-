# Smart Survey System (.NET 10)

Console app that captures validated user profiles, segments by **age** and **income**, asks **age-group based questions**, and provides a summary with optional **JSON export**.

## Build & Run
```powershell
# Inside SmartSurveySystem_net10_full
dotnet restore
dotnet build
dotnet run
```

## Menu
- **1)** Start new survey
- **2)** View summary report
- **3)** Export responses to `users.json`
- **4)** Exit

## Files
- `Program.cs` – menu + orchestration
- `UserProfile.cs` – model + validation
- `SegmentEngine.cs` – segmentation rules
- `SurveyManager.cs` – loads questions (from `survey_config.json`) and runs Q&A
- `UserRepository.cs` – in-memory store and `users.json` export
- `survey_config.json` – configurable questions; defaults used if this file is missing/invalid
- `users.json` – generated on export

## Notes
- Validation: `int.TryParse`, `double.TryParse`, `Enum.TryParse` with re-prompts
- Segmentation: `<18=Student`, `18–60=Professional`, `>60=Retired`; Income `<10k=Low`, `10k–100k=Mid`, `>100k=High`
- Questions are per **AgeGroup**
```
