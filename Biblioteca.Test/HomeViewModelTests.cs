using Moq;
using FluentAssertions;
using Biblioteca.ViewModel;
using Biblioteca.Database;
using Biblioteca.Services;
using Biblioteca.Model;

namespace Biblioteca.Test
{
    public class HomeViewModelTests
    {
        private readonly Mock<IAluguelRepository> _aluguelRepoMock;
        private readonly Mock<ILivroRepository> _livroRepoMock;
        private readonly Mock<IPessoaRepository> _pessoaRepoMock;
        private readonly Mock<INavigationService> _navigationServiceMock;
        private readonly Mock<IDialogService> _dialogServiceMock;
        private readonly HomeViewModel _viewModel;

        public HomeViewModelTests()
        {
            _aluguelRepoMock = new Mock<IAluguelRepository>();
            _livroRepoMock = new Mock<ILivroRepository>();
            _pessoaRepoMock = new Mock<IPessoaRepository>();
            _navigationServiceMock = new Mock<INavigationService>();
            _dialogServiceMock = new Mock<IDialogService>();

            // Configuração padrão para os mocks
            _livroRepoMock.Setup(r => r.GetAllBooksAsync()).ReturnsAsync(new List<Livro>());
            _pessoaRepoMock.Setup(r => r.GetAllPeoplesAsync()).ReturnsAsync(new List<Pessoa>());
            _aluguelRepoMock.Setup(r => r.GetAllAlugueisAsync()).ReturnsAsync(new List<Aluguel>());

            _viewModel = new HomeViewModel(
                _aluguelRepoMock.Object,
                _livroRepoMock.Object,
                _pessoaRepoMock.Object,
                _navigationServiceMock.Object,
                _dialogServiceMock.Object);
        }

        [Fact]
        public async Task AtualizarDados_QuandoRepositorioFalha_DeveExibirAlertaDeErro()
        {
            // Arrange
            _livroRepoMock.Setup(r => r.Init()).ThrowsAsync(new Exception("Erro de banco"));

            // Act
            await _viewModel.AtualizarDadosCommand.ExecuteAsync(null);

            // Assert
            _dialogServiceMock.Verify(d => d.ShowAlertAsync(
                "Erro", 
                "Não foi possível carregar os dados: Erro de banco", 
                "OK"), 
                Times.Once);
        }

        [Fact]
        public async Task AtualizarDados_DeveAtualizarTotaisCorretamente()
        {
            // Arrange
            var livros = new List<Livro> { new Livro { Id = 1 }, new Livro { Id = 2 } };
            var pessoas = new List<Pessoa> { new Pessoa { Id = 1 } };
            var alugueis = new List<Aluguel> 
            { 
                new Aluguel { Id = 1, DataDevolucao = DateTime.Now.AddDays(5) }, // No prazo
                new Aluguel { Id = 2, DataDevolucao = DateTime.Now.AddDays(-2) } // Atrasado
            };

            _livroRepoMock.Setup(r => r.GetAllBooksAsync()).ReturnsAsync(livros);
            _pessoaRepoMock.Setup(r => r.GetAllPeoplesAsync()).ReturnsAsync(pessoas);
            _aluguelRepoMock.Setup(r => r.GetAllAlugueisAsync()).ReturnsAsync(alugueis);

            // Act
            await _viewModel.AtualizarDadosCommand.ExecuteAsync(null);

            // Assert
            _viewModel.TotalLivros.Should().Be(2);
            _viewModel.TotalMembros.Should().Be(1);
            _viewModel.TotalAlugueis.Should().Be(2);
            _viewModel.TotalAtrasos.Should().Be(1);
        }

        [Fact]
        public async Task NovoAluguel_DeveNavegarParaAlugarLivro()
        {
            // Act
            await _viewModel.NewRentCommand.ExecuteAsync(null);

            // Assert
            _navigationServiceMock.Verify(n => n.GoToAsync("alugarLivro", null), Times.Once);
        }

        [Fact]
        public async Task NovaPessoa_DeveNavegarParaCadPessoa()
        {
            // Act
            await _viewModel.NewPeopleCommand.ExecuteAsync(null);

            // Assert
            _navigationServiceMock.Verify(n => n.GoToAsync("cadpessoa", null), Times.Once);
        }

        [Fact]
        public async Task NovoLivro_DeveNavegarParaCadLivro()
        {
            // Act
            await _viewModel.NewBookCommand.ExecuteAsync(null);

            // Assert
            _navigationServiceMock.Verify(n => n.GoToAsync("cadlivro", null), Times.Once);
        }

        [Fact]
        public async Task AtualizarDados_DeveChamarInitEmTodosOsRepositorios()
        {
            // Act
            await _viewModel.AtualizarDadosCommand.ExecuteAsync(null);

            // Assert
            _livroRepoMock.Verify(r => r.Init(), Times.AtLeastOnce);
            _pessoaRepoMock.Verify(r => r.Init(), Times.AtLeastOnce);
            _aluguelRepoMock.Verify(r => r.Init(), Times.AtLeastOnce);
        }

        [Fact]
        public async Task TotalAtrasos_DeveContarApenasAlugueisVencidos()
        {
            // Arrange
            var agora = DateTime.Now;
            var alugueis = new List<Aluguel>
            {
                new Aluguel { Id = 1, DataDevolucao = agora.AddDays(-1) }, // Atrasado
                new Aluguel { Id = 2, DataDevolucao = agora.AddDays(1) },  // No prazo
                new Aluguel { Id = 3, DataDevolucao = agora.AddMinutes(5) } // No prazo (quase vencendo)
            };

            _aluguelRepoMock.Setup(r => r.GetAllAlugueisAsync()).ReturnsAsync(alugueis);

            // Act
            await _viewModel.AtualizarDadosCommand.ExecuteAsync(null);

            // Assert
            _viewModel.TotalAtrasos.Should().Be(1);
        }
    }
}
