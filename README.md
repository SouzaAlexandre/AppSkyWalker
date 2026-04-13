# AppSkyWalker

Aplicativo WPF para Windows 11 que mantém o computador ativo movendo e clicando o mouse sempre dentro da área vermelha exibida na janela.

## Recursos
- Janela flutuante com tema escuro
- Barra própria com mover, minimizar e fechar
- Área vermelha com transparência ajustável
- Intervalos configuráveis de 1 a 10 segundos, em passos de 0,5
- Sempre no topo
- Minimizar para a bandeja do sistema
- Persistência de configurações em `%LocalAppData%\AppSkyWalker\settings.json`
- Ícone de relógio

## Requisitos
- SDK .NET 10 para Windows
- Windows 11 x64

## Como executar
- Execucao automatizada (recomendada):
	- Execute `executar.bat` na raiz do projeto.
	- O script encerra instancias anteriores do AppSkyWalker, faz `dotnet clean`, `dotnet build --configuration Release` e abre o executavel em `bin\x64\Release\net10.0-windows\AppSkyWalker.exe`.
- Execucao manual:
	- `dotnet build --configuration Release`
	- `bin\x64\Release\net10.0-windows\AppSkyWalker.exe`

## Solucao
- O arquivo de solucao aponta para `AppSkyWalker.csproj` na raiz do repositorio.

## Observação
Ao clicar em **X**, o aplicativo é minimizado para a bandeja. Para encerrar de verdade, use **Sair** no ícone da bandeja.


Observação: a transparência do app é aplicada apenas durante a execução. Ao fechar e abrir novamente, o valor volta para 0% para evitar que a janela inicie invisível.
