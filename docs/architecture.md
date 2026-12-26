# Структура проекта

```text
Ozon/
├── .editorconfig                          # Правила форматирования и стиля кода
├── .gitignore                             # Игнорируемые файлы Git
├── Ozon.slnx                              # Решение .NET
├── README.md                              # Описание проекта
├── docs/
│   ├── 3.2-MainTask.md                    # Общее задание (задача 3.2)
│   ├── 3.2-Task-Catalog.md                # Задание домена «Каталог товаров»
│   └── architecture.md                    # Структура и архитектура проекта
└── src/
    ├── Ozon.Domain/                       # Доменный слой
    │   ├── Ozon.Domain.csproj
    │   └── Common/                        # Базовые доменные примитивы
    │       ├── AggregateRoot.cs
    │       ├── DomainException.cs
    │       ├── Entity.cs
    │       ├── Error.cs
    │       ├── ErrorType.cs
    │       ├── IStronglyTypedId.cs
    │       └── Result.cs
    ├── Ozon.Application/                  # Слой приложения
    │   └── Ozon.Application.csproj
    └── Ozon.Infrastructure/               # Инфраструктура
        └── Ozon.Infrastructure.csproj
```
