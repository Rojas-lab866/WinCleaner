# WinCleaner

Тёмная утилита для очистки Windows (C# WinForms, один `.exe`, без установки).

## Что делает

- **Temp** — очищает `%TEMP%`, `%LOCALAPPDATA%\Temp`, `C:\Windows\Temp`
- **DXCache** — удаляет файлы внутри `%LOCALAPPDATA%\NVIDIA\DXCache` (саму папку не трогает)
- **Корзина** — очищает корзину
- **Старые файлы 30+ дней** — удаляет файлы старше 30 дней в `Downloads` и на `Рабочем столе`
- **Очистить всё** — выполняет все пункты по очереди

## Особенности

- Перед удалением показывает объём освобождаемого места и спрашивает подтверждение.
- Занятые файлы пропускаются, ошибки пишутся в лог.
- Лог операций в тёмном окне (Consolas, автопрокрутка).
- Прогресс-бар и статус «Операция выполнена».
- Кнопки блокируются во время работы, UI не зависает.
- После очистки вызывается `SHChangeNotify` — проводник обновляется сразу.
- `C:\Windows` и `Program Files` не трогаются (кроме `C:\Windows\Temp`).

## Сборка

Нужен `csc.exe` из .NET Framework 4.x (есть в Windows 10/11 по умолчанию).

1. Положи `WinCleaner.cs` и `build.bat` в одну папку.
2. Запусти `build.bat`.
3. Рядом появится `WinCleaner.exe`.

Или вручную:

```cmd
"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /out:WinCleaner.exe /r:System.Windows.Forms.dll /r:System.Drawing.dll WinCleaner.cs