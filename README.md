# MiniRouteOptimizer

## Atividade 02 — 2º Bimestre

O MiniRouteOptimizer representa uma pequena cidade por meio de um grafo direcionado e permite cadastrar conexões entre pontos, consultar vizinhos, calcular o menor caminho entre uma origem e um destino e ordenar diferentes rotas pelo custo total e pela quantidade de paradas.

Os trechos inicialmente marcados com `TODO` foram implementados, incluindo a representação do grafo, o algoritmo de Dijkstra com fila de prioridade, o tratamento de rotas inexistentes e a ordenação de rotas com critério de desempate.

## Objetivo

O objetivo do projeto é aplicar, de forma prática, os conceitos de:

* grafos;
* listas de adjacência;
* caminho mínimo;
* algoritmo de Dijkstra;
* filas de prioridade e Heaps;
* ordenação por múltiplos critérios;
* testes automatizados.

## Funcionalidades implementadas

### Representação do grafo

A classe `CityGraph` representa a cidade utilizando uma lista de adjacência. Cada ponto da cidade é armazenado como um vértice, e cada conexão entre dois pontos é representada por uma aresta contendo origem, destino e custo.

O grafo permite:

* cadastrar conexões entre pontos;
* consultar todos os vértices cadastrados;
* consultar todas as conexões;
* consultar os vizinhos de um ponto;
* impedir o cadastro de conexões com custo negativo.

### Cálculo do menor caminho

A classe `DijkstraService` utiliza o algoritmo de Dijkstra para encontrar a rota de menor custo entre dois pontos.

Durante o processamento, o algoritmo mantém:

* a menor distância conhecida para cada vértice;
* o vértice anterior de cada ponto visitado;
* uma fila de prioridade para processar primeiro os pontos com menor custo acumulado.

Quando o destino é alcançado, o caminho é reconstruído a partir do dicionário de predecessores.

Caso a origem ou o destino não exista, ou não seja possível chegar ao destino, o sistema retorna:

* uma lista de caminho vazia;
* custo total igual a `int.MaxValue`.

### Fila de prioridade e Heap

A implementação utiliza `PriorityQueue<string, int>`, disponível no .NET. Essa estrutura é baseada em Heap e permite remover de forma eficiente o elemento com a menor prioridade.

No algoritmo de Dijkstra, a prioridade corresponde ao custo acumulado da rota. Dessa forma, o próximo ponto analisado é sempre aquele que possui o menor custo conhecido naquele momento.

### Ordenação das rotas

A classe `RouteSorter` ordena as rotas utilizando dois critérios:

1. menor custo total;
2. menor quantidade de paradas, quando duas rotas possuem o mesmo custo.

A ordenação é realizada com `OrderBy` e `ThenBy`.

A quantidade de paradas de uma rota é calculada pela propriedade `Stops`, utilizando a quantidade de pontos do caminho menos um.

## Exemplo de execução

Considerando o grafo de exemplo criado pela classe `SampleGraphFactory`, a menor rota entre `Centro` e `Cliente` é:

```text
Centro -> Bairro B -> Bairro A -> Bairro C -> Bairro D -> Cliente
```

O custo total dessa rota é:

```text
13
```

## Tecnologias utilizadas

* .NET 8;
* C#;
* xUnit;
* `PriorityQueue`;
* LINQ.

## Estrutura do projeto

```text
MiniRouteOptimizer/
├── src/
│   └── MiniRouteOptimizer/
│       ├── Models/
│       │   ├── Edge.cs
│       │   └── RouteResult.cs
│       ├── Services/
│       │   ├── CityGraph.cs
│       │   ├── DijkstraService.cs
│       │   ├── RouteSorter.cs
│       │   └── SampleGraphFactory.cs
│       ├── MiniRouteOptimizer.csproj
│       └── Program.cs
├── tests/
│   └── MiniRouteOptimizer.Tests/
│       ├── CityGraphTests.cs
│       ├── DijkstraServiceTests.cs
│       ├── RouteSorterTests.cs
│       └── MiniRouteOptimizer.Tests.csproj
├── MiniRouteOptimizer.sln
└── README.md
```

## Pré-requisitos

Para executar o projeto, é necessário ter instalado:

* .NET SDK 8 ou superior;
* Git, caso o projeto seja clonado pelo GitHub.

Para verificar a instalação do .NET, execute:

```bash
dotnet --version
```

## Como executar o projeto

Na pasta raiz do projeto, execute:

```bash
dotnet restore
dotnet run --project src/MiniRouteOptimizer/MiniRouteOptimizer.csproj
```

A aplicação exibirá no terminal o menor caminho encontrado, o custo total da rota e a quantidade de rotas ordenadas.

## Como executar os testes

Na pasta raiz do projeto, execute:

```bash
dotnet restore
dotnet test
```

Os testes automatizados verificam:

* o cadastro e a consulta das conexões do grafo;
* a rejeição de custos negativos;
* o cálculo correto do menor caminho;
* o retorno adequado quando não existe uma rota;
* a ordenação das rotas pelo custo total;
* o desempate pela menor quantidade de paradas.

## Decisões de implementação

A lista de adjacência foi escolhida porque armazena somente as conexões existentes e permite consultar diretamente os vizinhos de cada ponto.

O algoritmo de Dijkstra foi utilizado porque os custos das conexões não podem ser negativos. A fila de prioridade melhora a seleção do próximo vértice a ser processado, priorizando sempre o menor custo acumulado.

A ordenação das rotas foi separada em uma classe própria para manter o código organizado, facilitar a realização dos testes e deixar cada classe responsável por uma função específica.

