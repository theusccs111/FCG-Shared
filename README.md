# FCG.Shared

## 📋 Introdução

**FCG.Shared** é um projeto de biblioteca compartilhada (NuGet package) que fornece componentes reutilizáveis para toda a plataforma FCG. Este projeto contém serviços de eventos, entidades transacionais, padrões comuns e utilitários utilizados por todos os microserviços.

## 🎯 Objetivos

- Centralizar código comum e reutilizável
- Padronizar estrutura de eventos entre microserviços
- Fornecer camada de abstração para Azure Service Bus
- Oferecer entidades base para persistência
- Reduzir duplicação de código
- Facilitar versionamento de contratos de eventos

## 🏗️ Arquitetura

### Estrutura de Pastas

```
FCG.Shared/
├── EventService/              # Serviço de eventos (publicação e consumo)
│   ├── Publisher/             # Publicador de eventos
│   ├── Consumer/              # Consumidor de eventos
│   ├── Contracts/             # Contratos (DTOs) de eventos
│   └── Enums/                 # Enumerações de domínio
├── EventLog/                  # Log de eventos para auditoria
│   ├── Contracts/             # Contratos de log
│   └── Publisher/             # Publicador de logs
├── Transactional/             # Entidades base para dados
│   └── Entity.cs              # Classe base para entidades
└── FCG.Shared.csproj         # Definição do projeto NuGet
```

## 🔧 Stack Tecnológico

- **Framework**: .NET 8.0 Standard Library
- **Mensageria**: Azure Service Bus SDK (v7.20.1+)
- **Persistência**: MongoDB Driver (v3.5.1+)
- **Padrão**: Pub/Sub assíncrono
- **Versionamento**: Semantic Versioning

## 📨 Serviço de Eventos (EventService)

### Arquitetura de Eventos

O **EventService** implementa o padrão **Publish-Subscribe** usando Azure Service Bus:

```
Microserviço A              Microserviço B
(Publisher)                 (Consumer)
    ↓                           ↑
[Gera Evento]           [Processa Evento]
    ↓                           ↑
EventService.Publisher    EventService.Consumer
    ↓                           ↑
┌───────────────────────────────────────────┐
│   Azure Service Bus Topic                 │
│   (ex: GameEvents, PaymentEvents)         │
└───────────────────────────────────────────┘
    ↓
[Subscribers recebem]
```

### Publisher (Publicador de Eventos)

#### Localização
`FCG.Shared.EventService.Publisher.IEventPublisher`

#### Responsabilidades
- Publicar eventos para Azure Service Bus
- Serializar eventos para JSON
- Gerenciar tópicos e subscrições
- Implementar retry logic

#### Uso
```csharp
// Injetar IEventPublisher
private readonly IEventPublisher _eventPublisher;

// Publicar evento
await _eventPublisher.PublishAsync(
    new GameCreatedEvent 
    { 
        GameId = gameId,
        Title = "Game Title",
        CreatedAt = DateTime.UtcNow
    }
);
```

### Consumer (Consumidor de Eventos)

#### Localização
`FCG.Shared.EventService.Consumer.IEventConsumer`
`FCG.Shared.EventService.Consumer.ServiceBus.ServiceBusEventConsumer`

#### Responsabilidades
- Consumir mensagens do Azure Service Bus
- Desserializar eventos
- Rotear para handlers apropriados
- Implementar dead-letter handling

#### Uso em Worker Service
```csharp
// Em Program.cs do Consumer
services.AddEventConsumer(configuration);

// Em Worker.cs
private readonly IEventConsumer _eventConsumer;

protected override async Task ExecuteAsync(CancellationToken stoppingToken)
{
    await _eventConsumer.StartListeningAsync(stoppingToken);
}
```

#### Handlers de Eventos
```csharp
public class GameCreatedEventHandler : IEventHandler<GameCreatedEvent>
{
    public async Task HandleAsync(GameCreatedEvent @event)
    {
        // Lógica para processar evento de jogo criado
        // Ex: Indexar em ElasticSearch, Atualizar cache, etc.
    }
}
```

### Contracts (Contratos de Eventos)

#### Estrutura Base
```csharp
public abstract class EventContract
{
    public Guid EventId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string EventType { get; set; }
}
```

#### Exemplos de Eventos

**GameEvents**
```csharp
public class GameCreatedEvent : EventContract
{
    public Guid GameId { get; set; }
    public string Title { get; set; }
    public decimal Price { get; set; }
}

public class GameUpdatedEvent : EventContract
{
    public Guid GameId { get; set; }
    public string Title { get; set; }
    public decimal NewPrice { get; set; }
}
```

**PaymentEvents**
```csharp
public class PaymentCompletedEvent : EventContract
{
    public Guid PaymentId { get; set; }
    public Guid UserId { get; set; }
    public decimal Amount { get; set; }
    public string OrderId { get; set; }
}

public class PaymentFailedEvent : EventContract
{
    public Guid PaymentId { get; set; }
    public string FailureReason { get; set; }
}
```

**LibraryEvents**
```csharp
public class LibraryGameAddedEvent : EventContract
{
    public Guid LibraryId { get; set; }
    public Guid GameId { get; set; }
    public DateTime AddedAt { get; set; }
}
```

### Enums (Enumerações Compartilhadas)

```csharp
public enum EventStatus
{
    Pending = 0,
    Processing = 1,
    Completed = 2,
    Failed = 3
}

public enum PaymentMethod
{
    CreditCard = 1,
    PayPal = 2,
    GooglePay = 3,
    ApplePay = 4
}
```

## 📋 Event Log (Auditoria)

### Propósito
Registrar historicamente todos os eventos processados para:
- Auditoria e compliance
- Troubleshooting
- Análise de comportamento
- Replay de eventos

### Estrutura
```csharp
public class EventLog
{
    public Guid Id { get; set; }
    public string EventType { get; set; }
    public string EventData { get; set; }
    public string Status { get; set; } // Success, Failed, Retrying
    public string Source { get; set; } // Qual microserviço publicou
    public DateTime CreatedAt { get; set; }
    public int RetryCount { get; set; }
}
```

### Uso
```csharp
// Publicador registra o log
await _eventLogPublisher.LogEventAsync(
    eventType: "GameCreatedEvent",
    eventData: JsonSerializer.Serialize(@event),
    source: "FCG-Games"
);
```

## 🧬 Transactional (Entidades Base)

### Entity.cs - Classe Base

```csharp
public abstract class Entity
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; }
    
    public virtual bool IsValid() => true;
}
```

### Benefícios
- Padronização de IDs (GUID)
- Rastreamento de datas
- Suporte a soft delete (`IsActive`)
- Validação base

### Implementação
```csharp
public class Game : Entity
{
    public string Title { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    
    public override bool IsValid()
    {
        return !string.IsNullOrWhiteSpace(Title) && Price >= 0;
    }
}
```

## 📦 NuGet Package

### Configuração
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <Version>1.0.11</Version>
    <PackageId>FCG.Shared</PackageId>
    <Description>Shared library for FCG microservices</Description>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Azure.Messaging.ServiceBus" Version="7.20.1" />
    <PackageReference Include="MongoDB.Driver" Version="3.5.1" />
  </ItemGroup>
</Project>
```

### Publicação
```bash
# Build
dotnet pack --configuration Release

# Publicar no NuGet (se configurado)
dotnet nuget push bin/Release/*.nupkg --api-key YOUR_API_KEY
```

### Consumo em Outro Projeto
```bash
dotnet add package FCG.Shared --version 1.0.11
```

## 📁 Estrutura Detalhada

### EventService/Publisher
- `IEventPublisher.cs`: Interface pública
- `EventPublisher.cs`: Implementação com Azure Service Bus
- `PublishOptions.cs`: Configurações de publicação
- `ServiceBusPublisher.cs`: Específico para Service Bus

### EventService/Consumer
- `IEventConsumer.cs`: Interface pública
- `IEventHandler.cs`: Interface para handlers
- `ServiceBus/ServiceBusEventConsumer.cs`: Implementação
- `ServiceBus/ServiceBusEventListener.cs`: Listener
- `Handlers/`: Diretório de handlers específicos

### EventService/Contracts
- `EventContract.cs`: Classe base
- `Game/`: GameCreatedEvent, GameUpdatedEvent, GameDeletedEvent
- `Payment/`: PaymentCompletedEvent, PaymentFailedEvent, etc.
- `Library/`: LibraryGameAddedEvent, etc.
- `User/`: UserCreatedEvent, UserUpdatedEvent

### EventService/Enums
- `EventStatus.cs`
- `PaymentMethod.cs`
- `PaymentStatus.cs`
- `UserRole.cs`

## 🚀 Como Usar

### Instalação
1. Adicionar referência ao projeto:
   ```bash
   dotnet add reference ../FCG-Shared/FCG.Shared.csproj
   ```

### Publicar Evento (em qualquer microserviço)
```csharp
using FCG.Shared.EventService.Publisher;

public class GameService
{
    private readonly IEventPublisher _eventPublisher;
    
    public async Task CreateGameAsync(CreateGameRequest request)
    {
        // Lógica de criação
        var game = new Game { /* ... */ };
        
        // Publicar evento
        await _eventPublisher.PublishAsync(
            new GameCreatedEvent
            {
                GameId = game.Id,
                Title = game.Title,
                CreatedAt = DateTime.UtcNow
            }
        );
    }
}
```

### Consumir Evento (em Consumer)
```csharp
using FCG.Shared.EventService.Consumer;

public class GameCreatedEventHandler : IEventHandler<GameCreatedEvent>
{
    public async Task HandleAsync(GameCreatedEvent @event)
    {
        // Processar evento
        Console.WriteLine($"Novo jogo criado: {@event.Title}");
    }
}
```

### Registrar no Startup
```csharp
// Program.cs
services.AddEventPublisher(configuration);
services.AddEventConsumer(configuration);
services.AddEventHandler<GameCreatedEventHandler>();
```

## 🔄 Fluxo Completo

```
1. FCG-Games.Api
   └─ POST /api/games (criar jogo)

2. GameService
   ├─ Valida dados
   ├─ Persiste em MongoDB
   └─ Publica GameCreatedEvent

3. FCG.Shared.EventService.Publisher
   └─ Envia para Azure Service Bus

4. Azure Service Bus
   └─ Distribui para subscribers

5. FCG-Libraries.Consumer
   ├─ Recebe GameCreatedEvent
   ├─ Processa com GameCreatedEventHandler
   └─ Atualiza índice de busca

6. FCG-Users.Consumer (opcional)
   └─ Atualiza trending games
```

## 📊 Versionamento de Eventos

Para manter compatibilidade:

```csharp
[EventVersion(1)]
public class GameCreatedEvent : EventContract
{
    public Guid GameId { get; set; }
    public string Title { get; set; }
}

// Próxima versão
[EventVersion(2)]
public class GameCreatedEventV2 : EventContract
{
    public Guid GameId { get; set; }
    public string Title { get; set; }
    public Guid DeveloperId { get; set; } // Campo novo
}
```

## 📚 Documentação

- [Azure Service Bus Docs](https://docs.microsoft.com/azure/service-bus-messaging/)
- [MongoDB Driver](https://www.mongodb.com/docs/drivers/csharp/)
- [.NET Dependency Injection](https://docs.microsoft.com/dotnet/core/extensions/dependency-injection)

## 📝 Changelog

### v1.0.11
- Suporte a Azure Service Bus 7.20.1
- MongoDB Driver 3.5.1
- Eventos base para Games, Payments, Libraries