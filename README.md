# Ibes.TextDistance — Levenshtein-Distanz für .NET

Autor: Marian Wendt et al.

Eine performante, gut getestete C#-Bibliothek zur Berechnung der **Levenshtein-Distanz** sowie einer **normalisierten Ähnlichkeit**. Enthält umfangreiche Unit- und Property-based-Tests (xUnit + FsCheck) sowie Code-Coverage.

## Features
- ✔️ Klassische Levenshtein-Distanz (Einfügen, Löschen, Ersetzen)
- ✔️ Speicheroptimierter O(min(m,n))-DP-Algorithmus (Zwei-Zeilen)
- ✔️ `Ordinal` vs. `OrdinalIgnoreCase` Vergleich
- ✔️ Normalisierte Distanz & Ähnlichkeit (0..1)
- ✔️ Umfangreiche Tests (xUnit, FsCheck, FluentAssertions) & Coverage (coverlet)
- ✔️ .NET 8 (LTS)

## Schnellstart
```bash
# Im Ordner LevenshteinLibrary
dotnet build

# Tests ausführen (inkl. Coverage)
dotnet test -p:CollectCoverage=true -p:CoverletOutputFormat=lcov
```

## API-Überblick
```csharp
// Distanz
int d = Levenshtein.Distance("kitten", "sitting"); // 3
int d2 = Levenshtein.Distance("a", "A", ignoreCase: true); // 0

// Normalisierte Werte
double nd = Similarity.NormalizedDistance("flaw", "lawn");   // 0.5
double sim = Similarity.Ratio("flaw", "lawn");               // 0.5
```

## Projekte
- `src/Ibes.TextDistance` – Class Library
- `tests/Ibes.TextDistance.Tests` – Testprojekt (xUnit, FsCheck)

## Lizenz
Only for internal use. All rights reserved.\
**Distribution is only allowed in <ins>binary form</ins> as part of a product, not as a standalone library.**

## Hinweise
Diese Implementierung nutzt **Ordinal**-Vergleich (optional **OrdinalIgnoreCase**). Kulturabhängige Vergleiche sind bewusst nicht enthalten, da Levenshtein auf Codepunkt-Ebene definiert ist und kulturabhängige Normalisierungen u. U. Vorverarbeitung erfordern.
