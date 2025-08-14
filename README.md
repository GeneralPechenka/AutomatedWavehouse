# Как запустить

Для того, чтобы запкстить проект, нужно его скопировать с помощью команды git pull https://github.com/GeneralPechenka/AutomatedWavehouse.git
Далее, можно построить решение либо средствами IDE, либо с помощью команд
- dotnet restore Domain.csproj
- dotnet restore Infrastructure.csproj
- dotnet restore Backend.csproj
- dotnet run --project Backend.csproj
Затем, в файле Frontend/wavehouse-frontend/src/Services/config.js нужно указать адрес, который прослушивает сервер.
- npm install
- npm run dev
