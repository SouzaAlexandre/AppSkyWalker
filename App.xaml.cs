using System;
using System.IO.Pipes;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace AppSkyWalker;

public partial class App : System.Windows.Application
{
	private const string NomeMutex = "AppSkyWalker.Singleton";
	private const string NomePipe = "AppSkyWalker.Singleton.Focus";

	private Mutex? _mutexInstancia;
	private CancellationTokenSource? _cancelamentoPipe;
	private bool _possuiMutexInstancia;

	protected override void OnStartup(StartupEventArgs e)
	{
		var criouMutex = false;
		_mutexInstancia = new Mutex(true, NomeMutex, out criouMutex);
		_possuiMutexInstancia = criouMutex;

		if (!criouMutex)
		{
			SolicitarFocoInstanciaExistente();
			Shutdown();
			return;
		}

		_cancelamentoPipe = new CancellationTokenSource();
		_ = EscutarSolicitacoesDeFocoAsync(_cancelamentoPipe.Token);

		base.OnStartup(e);

		var janelaPrincipal = new MainWindow();
		MainWindow = janelaPrincipal;
		janelaPrincipal.Show();
	}

	protected override void OnExit(ExitEventArgs e)
	{
		_cancelamentoPipe?.Cancel();
		_cancelamentoPipe?.Dispose();

		if (_possuiMutexInstancia)
		{
			_mutexInstancia?.ReleaseMutex();
		}

		_mutexInstancia?.Dispose();

		base.OnExit(e);
	}

	internal void EncerrarAplicacao()
	{
		MainWindow?.Close();
		Shutdown();
	}

	internal void TrazerJanelaParaFrente()
	{
		if (MainWindow is not MainWindow janela)
		{
			return;
		}

		janela.RestaurarJanelaPrincipal();
	}

	private async Task EscutarSolicitacoesDeFocoAsync(CancellationToken cancellationToken)
	{
		while (!cancellationToken.IsCancellationRequested)
		{
			try
			{
				using var servidor = new NamedPipeServerStream(
					NomePipe,
					PipeDirection.In,
					1,
					PipeTransmissionMode.Byte,
					PipeOptions.Asynchronous);

				await servidor.WaitForConnectionAsync(cancellationToken);

				await Dispatcher.InvokeAsync(TrazerJanelaParaFrente);
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch
			{
				await Task.Delay(250, cancellationToken);
			}
		}
	}

	private static void SolicitarFocoInstanciaExistente()
	{
		try
		{
			using var cliente = new NamedPipeClientStream(".", NomePipe, PipeDirection.Out);
			cliente.Connect(500);
		}
		catch
		{
			// Sem fallback adicional: apenas evita abrir nova instância.
		}
	}
}
