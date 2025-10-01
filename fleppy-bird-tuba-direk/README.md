# Flappy Bird (C# WinForms)

Bu repo .NET 8 WinForms ile yazilmis basit bir Flappy Bird oyununu icerir.

## Calistirma
1. .NET 8 SDK yüklü olsun.
2. Derle:
```bash
dotnet build FlappyBirdGame/FlappyBirdGame.csproj -c Release
```
3. Calistir:
```bash
dotnet run --project FlappyBirdGame/FlappyBirdGame.csproj -c Release
```

## Kontroller
- Space: Zipla
- Oyun bittiginde Space ile yeniden baslat

## Ozellikler
- Rastgele aralikli borular ve skor artisi
- Basit fizik: yercekimi ve ziplama
