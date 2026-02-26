# 🚀 Instrucțiuni pentru GitHub Release

## Pasul 1: Creează Repository pe GitHub

1. Mergi pe https://github.com/new
2. **Repository name**: `archive-extractor`
3. **Description**: `Modern Windows Archive Extractor with Dark Mode Support - ZIP, 7Z, RAR`
4. Bifează **Public**
5. **NU** bifa "Add a README file" (già avem unul)
6. Click **Create repository**

## Pasul 2: Push codul pe GitHub

Copiază și rulează aceste comenzi în terminal:

```bash
git remote add origin https://github.com/YOUR_USERNAME/archive-extractor.git
git branch -M main
git push -u origin main
git push origin v1.0.0
```

**Înlocuiește `YOUR_USERNAME` cu username-ul tău GitHub!**

## Pasul 3: Creează Release pe GitHub

1. Du-te la repository-ul tău pe GitHub
2. Click **Releases** → **Create a new release**
3. **Tag**: Alege `v1.0.0` (din dropdown)
4. **Title**: `Archive Extractor v1.0.0`
5. **Description**:
```markdown
# 🎉 Archive Extractor v1.0.0

Modern Windows application for archive management with dark mode support.

## ✨ Features
- 🌙 **Auto Dark Mode** - Follows Windows theme
- 📦 **Multi-Format Support**: ZIP (native), 7Z & RAR (via 7-Zip)
- 🔄 **Auto Extraction** with progress bar
- 🎨 **Modern Interface** - Windows Forms with WinUI 3 styling
- 📂 **Auto Folder Open** after extraction

## 📥 Download & Install
1. Download `ArchiveExtractor-v1.0.0-win-x64.zip`
2. Extract all files
3. Run `ZipExtractor.exe`

## 🔧 Requirements
- Windows 10/11
- [7-Zip](https://www.7-zip.org/) (optional, for 7Z/RAR support)
```

6. **Attach files**: Drag `ArchiveExtractor-v1.0.0-win-x64.zip` din Explorer
7. Click **Publish release**

## ✅ Gata!

Repository-ul tău va fi disponibil la:
`https://github.com/YOUR_USERNAME/archive-extractor`

Release-ul va fi la:
`https://github.com/YOUR_USERNAME/archive-extractor/releases/tag/v1.0.0`