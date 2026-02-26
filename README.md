# Archive Extractor (Modern Windows Forms)

O aplicație Windows modernă pentru gestionarea fișierelor arhivă cu interfață dark mode și suport multi-format.
Utilizează Windows Forms modern cu design inspirat din WinUI 3.

## ✨ **Funcționalități noi**

### 🌙 **Dark Mode automat**
- Detectare automată a temei sistemului Windows
- Interfață adaptivă care urmează setările de culoare ale sistemului
- Culori optimizate pentru ambele teme (luminos și întunecat)

### 📦 **Suport multi-format îmbunătățit**
- **ZIP** - Extragere completă automată ✅
- **7Z** - Extragere directă prin 7-Zip (dacă este instalat) ✅  
- **RAR** - Extragere directă prin 7-Zip (dacă este instalat) ✅
- **TAR, GZ, BZ2, XZ, CAB, ISO, ACE, ARJ** - Recunoscute cu dialog inteligent 🔄
- Extragere nativă pentru formatele principale
- Design modern pentru toate tipurile de arhive
- Progress bar cu dark mode automat

## Formate suportate

- ✅ **ZIP** - Extragere completă automată cu progress bar
- ✅ **7Z** - Extragere directă automată (necesită 7-Zip instalat)
- ✅ **RAR** - Extragere directă automată (necesită 7-Zip instalat)  
- 🔄 **TAR, GZ, BZ2, XZ** - Recunoscute, deschidere cu aplicația implicită
- 🔄 **CAB, ISO** - Recunoscute, deschidere cu aplicația implicită
- 🔄 **ACE, ARJ** - Recunoscute, deschidere cu aplicația implicită

## Funcționalități

- **🌙 Dark Mode**: Detectare automată și interfață adaptivă
- **📂 Deschidere**: Deschide fișierul arhivă cu aplicația implicită de Windows
- **📦 Extragere**: Extrage conținutul arhivei ZIP, șterge fișierul arhivă original, și deschide folderul cu fișierele extrase  
- **🎨 Interfață modernă**: Design modern Windows Forms cu styling WinUI 3
- **📊 Progress bar elegant**: Feedback vizual pentru procesul de extragere
- **🔍 Recunoaștere format**: Identificare automată a tipului de arhivă

## Îmbunătățiri tehnice

- **Detecție tema Windows**: Registry-based dark mode detection
- **Interfață responsivă**: Culori adaptive pentru dark/light mode
- **Messagebox îmbunătățit**: Informații clare pentru fiecare format
- **Error handling**: Gestionare elegantă a erorilor

## Cerințe de sistem

- Windows 10 sau mai nou
- .NET 8.0 Runtime sau SDK

## Cerințe opționale

- **7-Zip** - Pentru extragerea automată a formatelor 7Z și RAR
  - Descarcă de la: https://www.7-zip.org/
  - Aplicația va detecta automat instalarea 7-Zip
  - Fără 7-Zip: formatele vor fi deschise cu aplicația implicită

## Instalare .NET SDK

1. Descarcă .NET 8.0 SDK de la: https://dotnet.microsoft.com/download/dotnet/8.0
2. Instalează SDK-ul urmând instrucțiunile de pe site

## Compilare

```bash
dotnet build
```

## Executare

```bash
dotnet run -- "cale_catre_fisier.zip"
# SAU
dotnet run -- "cale_catre_fisier.rar"
# SAU
dotnet run -- "cale_catre_fisier.7z"
```

**Executabilul compilat** se găsește în: `bin\Debug\net8.0-windows10.0.19041.0\ZipExtractor.exe`

## Asocierea cu fișierele arhivă

Pentru a face aplicația să se deschidă automat când se dă dublu-click pe un fișier arhivă:

1. Click dreapta pe un fișier ZIP/RAR/7Z
2. Alege "Deschide cu" → "Alege o altă aplicație"
3. Navighează la locația unde ai compilat aplicația și alege `ZipExtractor.exe`
4. Bifează "Folosește întotdeauna această aplicație pentru a deschide fișierele .[extensia]"

## Structura proiectului

- `ZipExtractor.csproj` - Fișierul de proiect C# pentru WinUI 3
- `App.xaml` / `App.xaml.cs` - Punctul de intrare al aplicației WinUI 3
- `MainWindow.xaml` / `MainWindow.xaml.cs` - Fereastra principală cu logica aplicației
- `app.manifest` - Manifestul aplicației pentru compatibilitate Windows
- `Assets/` - Imagini și iconițe pentru aplicația WinUI 3

## Instruțiuni de utilizare

1. Asociază aplicația cu fișierele arhivă (vezi secțiunea de mai sus)
2. Dă dublu-click pe un fișier ZIP/RAR/7Z/etc.
3. Se va deschide o fereastră cu două butoane:
   - **Deschidere**: Deschide arhiva cu aplicația Windows implicită
   - **Extragere**: Extrage automat fișierele, șterge arhiva și deschide folderul