# Daily Task

<p align="center">
  <img alt="GitHub language count" src="https://img.shields.io/github/languages/count/whateverlcs/daily-task?color=green">
  
  <img alt="GitHub Size Repository" src="https://img.shields.io/github/repo-size/whateverlcs/daily-task?color=green">
    
  <img alt="GitHub Last Commit" src="https://img.shields.io/github/last-commit/whateverlcs/daily-task?color=green">
  
  <img alt="GitHub Stars Repository" src="https://img.shields.io/github/stars/whateverlcs/daily-task?style=social">
</p>


O Daily Task é um gerenciador de tarefas pessoal projetado para transformar a rotina em uma jornada de conquistas. Diferente de listas de tarefas comuns, este sistema utiliza elementos de RPG e Gamificação para incentivar a disciplina e o foco.

## 🖥 Layout
<p align="center">
  <img alt="Home" title="Home" src="https://i.imgur.com/argjZnq.jpeg">
  
  <img alt="New-Task" title="New Task" src="https://i.imgur.com/KHNeUO6.jpeg">
  
  <img alt="Edit-Task" title="Edit Task" src="https://i.imgur.com/hwFmywj.jpeg">
  
  <img alt="Rewards" title="Rewards" src="https://i.imgur.com/ahUmKbe.jpeg">
  
  <img alt="New-Reward" title="New Reward" src="https://i.imgur.com/emd2KMb.jpeg">
  
  <img alt="Edit-Reward" title="Edit Reward" src="https://i.imgur.com/TyXJjuc.jpeg">
  
  <img alt="Profile" title="Profile" src="https://i.imgur.com/feJqmWU.jpeg">
</p>

## Pré-Requisitos

1. .NET
2. SQL Server
3. Docker

## Como usar

1. Clone o repositório: `git clone https://github.com/whateverlcs/daily-task`.
2. Rode no console para a criação do container `docker run -d --name seq -e ACCEPT_EULA=Y -e SEQ_FIRSTRUN_NOAUTHENTICATION=true -p 5341:5341 -p 8080:80 datalust/seq`
3. Navegue até o diretório da solução do projeto: `cd daily-task`.
4. Realize o Build e rode a solução.

## Ferramentas Utilizadas

- .NET
- SQL Server
- Entity Framework Core
- Dapper
- FluentMigrator / FluentMigrator.Runner
- AutoMapper
- FluentValidation
- Caliburn
- Material Design
- Docker

## Contribuições

- Pull requests são bem vindos. Para maiores mudanças, por favor abra um issue para discutir o que você deseja que seja alterado.
