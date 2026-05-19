using Carrinho.ViewModels;

namespace Carrinho
{
    public partial class MainPage : ContentPage
    {
        private readonly ControleViewModel _viewModel;

        public MainPage()
        {
            InitializeComponent();
            _viewModel = IPlatformApplication.Current!.Services.GetRequiredService<ControleViewModel>();
            BindingContext = _viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            this.Focus();
        }

        // Handlers desktop (click com delay simulado)
        private async void OnBtnFrente(object sender, EventArgs e)
        {
            _viewModel.OnKeyDown("W");
            await Task.Delay(100);
            _viewModel.OnKeyUp("W");
        }

        private async void OnBtnEsquerda(object sender, EventArgs e)
        {
            _viewModel.OnKeyDown("A");
            await Task.Delay(100);
            _viewModel.OnKeyUp("A");
        }

        private async void OnBtnRe(object sender, EventArgs e)
        {
            _viewModel.OnKeyDown("S");
            await Task.Delay(100);
            _viewModel.OnKeyUp("S");
        }

        private async void OnBtnDireita(object sender, EventArgs e)
        {
            _viewModel.OnKeyDown("D");
            await Task.Delay(100);
            _viewModel.OnKeyUp("D");
        }

        private async void OnBtnParar(object sender, EventArgs e)
        {
            _viewModel.OnKeyDown("X");
            await Task.Delay(50);
            _viewModel.OnKeyUp("X");
        }

        private async void OnBtnTestar(object sender, EventArgs e)
        {
            await _viewModel.TestarConexaoAsync();
        }

        private void OnBtnLimpar(object sender, EventArgs e)
        {
            _viewModel.Limpar();
        }

        private async void OnBtnConectar(object sender, EventArgs e)
        {
            var nome = EntryNomeDispositivo.Text?.Trim();
            if (string.IsNullOrEmpty(nome))
                return;

            await _viewModel.ConectarAsync(nome);
        }

        // Handlers Android: press inicia movimento, release para
        private void OnBtnDirecaoPressed(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is string tecla)
                _viewModel.OnKeyDown(tecla);
        }

        private void OnBtnDirecaoReleased(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is string tecla)
                _viewModel.OnKeyUp(tecla);
        }
    }
}
