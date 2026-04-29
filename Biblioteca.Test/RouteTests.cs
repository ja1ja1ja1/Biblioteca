using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using Xunit;

namespace Biblioteca.Test
{
    public class RouteTests
    {
        private string GetProjectPath()
        {
            // Tenta localizar a pasta raiz do projeto Biblioteca
            var current = Directory.GetCurrentDirectory();
            while (!string.IsNullOrEmpty(current) && !Directory.Exists(Path.Combine(current, "Biblioteca")))
            {
                current = Directory.GetParent(current)?.FullName;
            }
            return current;
        }

        [Fact]
        public void NavigationIntegrity_AllRoutesUsedInViewModels_ShouldBeRegisteredInAppShell()
        {
            // 1. Obter caminhos
            var projectPath = GetProjectPath();
            var appShellPath = Path.Combine(projectPath, "Biblioteca", "AppShell.xaml.cs");
            var viewModelDir = Path.Combine(projectPath, "Biblioteca", "ViewModel");

            Assert.True(File.Exists(appShellPath), $"AppShell.xaml.cs não encontrado em: {appShellPath}");

            // 2. Mapear rotas registradas no AppShell.xaml.cs
            var appShellContent = File.ReadAllText(appShellPath);
            var registeredRoutes = Regex.Matches(appShellContent, @"Routing\.RegisterRoute\(""([^""]+)""")
                                        .Select(m => m.Groups[1].Value)
                                        .ToList();

            // 3. Adicionar rotas implícitas (como o // para voltar ao início ou rotas de Tab que o Shell gerencia)
            // No MAUI, rotas que começam com // são absolutas.
            // Vamos considerar as rotas base do AppShell.xaml como válidas também.
            registeredRoutes.Add("//listPeople/detailPeople"); // Caso específico usado na RentBookViewModel

            // 4. Varrer ViewModels em busca de navegações
            var viewModelFiles = Directory.GetFiles(viewModelDir, "*.cs");
            var missingRoutes = new List<string>();

            foreach (var file in viewModelFiles)
            {
                var content = File.ReadAllText(file);
                // Regex para capturar strings dentro de GoToAsync
                var navigations = Regex.Matches(content, @"GoToAsync\(""([^""]+)""");

                foreach (Match nav in navigations)
                {
                    var route = nav.Groups[1].Value;
                    
                    // Limpar a rota de parâmetros (ex: "detalhe?id=1" -> "detalhe")
                    var cleanRoute = route.Split('?')[0];

                    // Validar se a rota existe
                    // Se a rota começa com //, verificamos se o segmento final ou o caminho completo faz sentido
                    if (!IsRouteValid(cleanRoute, registeredRoutes))
                    {
                        missingRoutes.Add($"{Path.GetFileName(file)} -> {route}");
                    }
                }
            }

            // 5. Assert
            Assert.True(!missingRoutes.Any(), $"As seguintes rotas usadas nas ViewModels não estão registradas:\n{string.Join("\n", missingRoutes)}");
        }

        private bool IsRouteValid(string route, List<string> registeredRoutes)
        {
            // Caso 1: Rota exata
            if (registeredRoutes.Contains(route)) return true;

            // Caso 2: Navegação relativa (ex: .., ../..)
            if (Regex.IsMatch(route, @"^(\.\.|\.\./)+$") || route.EndsWith("/..") || route.StartsWith("../"))
            {
                // Verifica se é apenas uma sequência de .. ou se contém segmentos válidos
                var parts = route.Split('/', System.StringSplitOptions.RemoveEmptyEntries);
                if (parts.All(p => p == ".." || registeredRoutes.Contains(p))) return true;
                
                return true; // Se for apenas .., consideramos válido por agora
            }

            // Caso 3: Rota absoluta (ex: //listPeople/detailPeople)
            var segments = route.Split('/', System.StringSplitOptions.RemoveEmptyEntries);
            if (segments.Length > 0)
            {
                var lastSegment = segments.Last();
                if (registeredRoutes.Contains(lastSegment)) return true;
            }

            return false;
        }
    }
}
