using Moq;
using FluentAssertions;
using Biblioteca.ViewModel;
using Biblioteca.Database;
using Biblioteca.Services;
using Biblioteca.Model;
using System.Collections.ObjectModel;

namespace Biblioteca.Test
{
    public class RentBookViewModelTests
    {
        private readonly Mock<IAluguelRepository> _aluguelRepoMock;
        private readonly Mock<ILivroRepository> _livroRepoMock;
        private readonly Mock<IPessoaRepository> _pessoaRepoMock;
        private readonly Mock<INavigationService> _navigationServiceMock;
        private readonly Mock<IDialogService> _dialogServiceMock;
        private readonly RentBookViewModel _viewModel;

        public RentBookViewModelTests()
        {
            _aluguelRepoMock = new Mock<IAluguelRepository>();
            _livroRepoMock = new Mock<ILivroRepository>();
            _pessoaRepoMock = new Mock<IPessoaRepository>();
            _navigationServiceMock = new Mock<INavigationService>();
            _dialogServiceMock = new Mock<IDialogService>();

            // Setup padrão
            _pessoaRepoMock.Setup(r => r.GetAllPeoplesAsync()).ReturnsAsync(new List<Pessoa> { new Pessoa { Id = 1, Nome = "João" } });
            _livroRepoMock.Setup(r => r.GetAllBooksAsync()).ReturnsAsync(new List<Livro> { new Livro { Id = 1, Titulo = "Dom Casmurro" } });

            _viewModel = new RentBookViewModel(
                _livroRepoMock.Object,
                _aluguelRepoMock.Object,
                _pessoaRepoMock.Object,
                _navigationServiceMock.Object,
                _dialogServiceMock.Object);
        }

        [Fact]
        public void EstadoInicial_DeveEstarNaEtapa1()
        {
            _viewModel.Etapa1.Should().BeTrue();
            _viewModel.Etapa2.Should().BeFalse();
            _viewModel.Etapa3.Should().BeFalse();
            _viewModel.Etapa4.Should().BeFalse();
            _viewModel.ProgressValue.Should().Be(0.25);
            _viewModel.Sessao1.Should().Be("🔵");
            _viewModel.BtnAlugarOn.Should().Be("false");
        }

        [Fact]
        public async Task SelectedPessoa_DeveCarregarLivrosEAvancarParaEtapa2()
        {
            // Arrange
            var pessoa = new Pessoa { Id = 1, Nome = "João" };

            // Act
            await _viewModel.SelectedPessoaCommand.ExecuteAsync(pessoa);

            // Assert
            _viewModel.Etapa2.Should().BeTrue();
            _viewModel.NomePessoa.Should().Be("João");
            _viewModel.ProgressValue.Should().Be(0.50);
            _livroRepoMock.Verify(r => r.Init(), Times.Once);
            _livroRepoMock.Verify(r => r.GetAllBooksAsync(), Times.Once);
            _viewModel.ListaLivro.Should().NotBeEmpty();
        }

        [Fact]
        public void SelectedLivro_DeveAvancarParaEtapa3()
        {
            // Arrange
            var livro = new Livro { Id = 1, Titulo = "Dom Casmurro" };

            // Act
            _viewModel.SelectedLivroCommand.Execute(livro);

            // Assert
            _viewModel.Etapa3.Should().BeTrue();
            _viewModel.NomeLivro.Should().Be("Dom Casmurro");
            _viewModel.ProgressValue.Should().Be(0.75);
        }

        [Fact]
        public void SelecionarDoacao_DeveAvancarParaEtapa4EAtivarBotao()
        {
            // Act
            _viewModel.Doacao = "Arroz";

            // Assert
            _viewModel.Etapa4.Should().BeTrue();
            _viewModel.BtnAlugarOn.Should().Be("true");
            _viewModel.ProgressValue.Should().Be(1.0);
        }

        [Fact]
        public void VoltarEtapa_DeveRetrocederCorretamente()
        {
            // Arrange - Ir até a etapa 3
            _viewModel.SelectedPessoaCommand.ExecuteAsync(new Pessoa { Id = 1 });
            _viewModel.SelectedLivroCommand.Execute(new Livro { Id = 1 });
            _viewModel.Etapa3.Should().BeTrue();

            // Act
            _viewModel.VoltarEtapaCommand.Execute(null);

            // Assert
            _viewModel.Etapa2.Should().BeTrue();
            _viewModel.ProgressValue.Should().Be(0.50);

            // Act 2
            _viewModel.VoltarEtapaCommand.Execute(null);

            // Assert 2
            _viewModel.Etapa1.Should().BeTrue();
            _viewModel.ProgressValue.Should().Be(0.25);
        }

        [Fact]
        public async Task Alugar_QuandoConfirmado_DeveSalvarENavegar()
        {
            // Arrange
            _dialogServiceMock.Setup(d => d.ShowConfirmAsync(It.IsAny<string>(), It.IsAny<string>(), "Sim", "Não"))
                .ReturnsAsync(true);
            
            // Simular preenchimento (necessário para o objeto Aluguel)
            var pessoa = new Pessoa { Id = 1, Nome = "João" };
            var livro = new Livro { Id = 1, Titulo = "Dom Casmurro" };
            await _viewModel.SelectedPessoaCommand.ExecuteAsync(pessoa);
            _viewModel.SelectedLivroCommand.Execute(livro);
            _viewModel.Doacao = "Arroz";

            // Act
            await _viewModel.AlugarCommand.ExecuteAsync(null);

            // Assert
            _aluguelRepoMock.Verify(r => r.AddAluguel(It.IsAny<Aluguel>()), Times.Once);
            _navigationServiceMock.Verify(n => n.GoToAsync("//listPeople/detailPeople", null), Times.Once);
        }

        [Fact]
        public async Task Alugar_QuandoCancelado_NaoDeveSalvarNemNavegar()
        {
            // Arrange
            _dialogServiceMock.Setup(d => d.ShowConfirmAsync(It.IsAny<string>(), It.IsAny<string>(), "Sim", "Não"))
                .ReturnsAsync(false);

            // Act
            await _viewModel.AlugarCommand.ExecuteAsync(null);

            // Assert
            _aluguelRepoMock.Verify(r => r.AddAluguel(It.IsAny<Aluguel>()), Times.Never);
            _navigationServiceMock.Verify(n => n.GoToAsync(It.IsAny<string>(), It.IsAny<IDictionary<string, object>>()), Times.Never);
        }

        [Fact]
        public async Task CarregarDadosIniciais_DevePreencherListaPessoas()
        {
            // O construtor já chama o comando, então verificamos se a lista foi preenchida
            _viewModel.ListaPessoa.Should().NotBeEmpty();
            _pessoaRepoMock.Verify(r => r.Init(), Times.Once);
            _pessoaRepoMock.Verify(r => r.GetAllPeoplesAsync(), Times.Once);
        }
        [Fact]
        public async Task SelectedPessoa_QuandoNulo_NaoDeveAvancarEtapa()
        {
            // Act
            await _viewModel.SelectedPessoaCommand.ExecuteAsync(null);

            // Assert
            _viewModel.Etapa1.Should().BeTrue();
            _viewModel.Etapa2.Should().BeFalse();
        }

        [Fact]
        public void SelectedLivro_QuandoNulo_NaoDeveAvancarEtapa()
        {
            // Act
            _viewModel.SelectedLivroCommand.Execute(null);

            // Assert
            _viewModel.Etapa1.Should().BeTrue();
            _viewModel.Etapa3.Should().BeFalse();
        }

        [Fact]
        public async Task CarregarDadosIniciais_QuandoFalha_DeveExibirAlerta()
        {
            // Arrange
            _pessoaRepoMock.Setup(r => r.Init()).ThrowsAsync(new Exception("Erro ao iniciar banco"));

            // Act
            await _viewModel.CarregarDadosIniciaisCommand.ExecuteAsync(null);

            // Assert
            _dialogServiceMock.Verify(d => d.ShowAlertAsync("Erro", It.Is<string>(s => s.Contains("Erro ao iniciar banco")), "OK"), Times.Once);
        }

        [Fact]
        public async Task SelectedPessoa_QuandoFalhaCarregarLivros_DeveExibirAlerta()
        {
            // Arrange
            _livroRepoMock.Setup(r => r.Init()).ThrowsAsync(new Exception("Erro no banco de livros"));
            var pessoa = new Pessoa { Id = 1, Nome = "João" };

            // Act
            await _viewModel.SelectedPessoaCommand.ExecuteAsync(pessoa);

            // Assert
            _dialogServiceMock.Verify(d => d.ShowAlertAsync("Erro", It.Is<string>(s => s.Contains("Erro no banco de livros")), "OK"), Times.Once);
        }

        [Fact]
        public async Task Alugar_QuandoSalvarFalha_DeveExibirAlerta()
        {
            // Arrange
            _dialogServiceMock.Setup(d => d.ShowConfirmAsync(It.IsAny<string>(), It.IsAny<string>(), "Sim", "Não"))
                .ReturnsAsync(true);
            _aluguelRepoMock.Setup(r => r.AddAluguel(It.IsAny<Aluguel>())).ThrowsAsync(new Exception("Erro ao salvar"));

            // Preencher dados básicos
            await _viewModel.SelectedPessoaCommand.ExecuteAsync(new Pessoa { Id = 1 });
            _viewModel.SelectedLivroCommand.Execute(new Livro { Id = 1 });
            _viewModel.Doacao = "Banana";

            // Act
            await _viewModel.AlugarCommand.ExecuteAsync(null);

            // Assert
            _dialogServiceMock.Verify(d => d.ShowAlertAsync("Erro", It.Is<string>(s => s.Contains("Erro ao salvar")), "OK"), Times.Once);
        }
    }
}
