#!/bin/bash

# Pasii pentru upload pe GitHub
echo "=== GitHub Upload Script ==="

# 1. Updateaza remote cu username-ul tau
echo "1. Actualizeaza remote-ul cu username-ul tau GitHub:"
echo "git remote set-url origin https://github.com/TU_USERNAME/archive-extractor.git"
echo ""

# 2. Push code
echo "2. Upload codul:"
echo "git push -u origin main"
echo ""

# 3. Push tag pentru release
echo "3. Upload tag pentru release:"
echo "git push origin v1.0.0"
echo ""

echo "=== Rezultat asteptat: ==="
echo "✅ Repository: https://github.com/TU_USERNAME/archive-extractor"
echo "✅ Release tag: v1.0.0"
echo "✅ Release file: ArchiveExtractor-v1.0.0-win-x64.zip"
echo ""
echo "4. Du-te pe GitHub Releases si attach fisierul ZIP!"