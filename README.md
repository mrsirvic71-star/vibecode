# Vibecode

Собственное приложение на базе открытых ресурсов OpenCode V2 (`anomalyco/opencode`, MIT). Не аффилировано с командой OpenCode.

## Что внутри
- **TUI, CLI и веб/HTTP-сервер** в одном бинарнике `vibecode.exe` (261 МБ)
- **Только один провайдер** `Vibecode Models` (`freellmapi`) — остальные запрещены политикой `policies` в `opencode.json`, поэтому модель не «прыгает»
- **353 модели** через локальный роутер `C:\Users\alex_\freellmapi` (`127.0.0.1:3001`), по умолчанию `freellmapi/auto`
- Команда `vibecode ip` — смена/просмотр исходящего IP через прокси **без установки чего-либо**

## Запуск
- Ярлык `Vibecode` на рабочем столе (создаётся `make-shortcut.ps1`)
- Или вручную:
```powershell
powershell -ExecutionPolicy Bypass -File D:\my-opencode\launch.ps1 -Mode tui
powershell -ExecutionPolicy Bypass -File D:\my-opencode\launch.ps1 -Mode web -Port 4096
```

## Смена IP
```powershell
vibecode ip status                                  # текущий IP и прокси
vibecode ip set --endpoint socks5h://host:1080      # сменить IP через прокси
vibecode ip reset                                   # сбросить на системный прокси
```
Команда сама проверяет IP до/после через `api.ipify.org`, пишет `PROXY_URL` в `.env` роутера и перезапускает его. Ничего дополнительно ставить не нужно.

## Лимиты
Сняты локальные ограничения роутера (`.env`): `PROXY_RATE_LIMIT_RPM=0`, `ADMIN_RATE_LIMIT_RPM=0`, `PROVIDER_DAILY_REQUEST_CAP_OPENROUTER=0`, `REQUEST_BODY_LIMIT_MB=128`. Хостовые `:free` модели (OpenRouter и др.) всё равно имеют квоты провайдера — безлимит王老师 только локальные веса, но ты просил ничего не ставить, поэтому они не подключались.

## Конфиг
- `D:\my-opencode\opencode.json` — провайдер, модель, политики
- `D:\my-opencode\.config\opencode` — изолированный конфиг (глобальный `~/.config/opencode` не трогается)

## Размеры
- Исходники (`--depth 1`): 426.8 МБ
- Зависимости `node_modules`: ~1.2 ГБ
- `vibecode.exe`: 261 МБ
- Кэш Bun: `D:\bun-cache`, временные файлы: `D:\tmp` (диск `C:` не используется)
