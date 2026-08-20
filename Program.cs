using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Diagnostics;

// Coloque isso no início do seu app (ex: no Program.cs ou no construtor do Form principal)
QuestPDF.Settings.License = LicenseType.Community;

string diretorioImagens = @"C:\Users\carlo\Downloads\Photos-1-001"; // Substitua pelo caminho real
string caminhoSaidaPdf = @"C:\Users\carlo\Downloads\Tde-1-contabilidade.pdf"; // Substita pelo caminho real

var geradorPdf = new GeradorPdfDesktop();

await geradorPdf.GerarEAbrirPdfAsync(diretorioImagens, caminhoSaidaPdf);

if (File.Exists(caminhoSaidaPdf))
{
    Console.WriteLine($"PDF gerado com sucesso em: {caminhoSaidaPdf}");
}
else
{
    Console.WriteLine("Falha ao gerar o PDF.");
}


public class GeradorPdfDesktop
{
    // Note o "async Task", é aqui que a mágica da interface fluida acontece
    public async Task GerarEAbrirPdfAsync(string diretorioImagens, string caminhoSaidaPdf)
    {
        var extensoesSuportadas = new[] { ".jpg", ".jpeg", ".png" };

        var fotos = Directory.EnumerateFiles(diretorioImagens)
            .Where(arquivo => extensoesSuportadas.Contains(Path.GetExtension(arquivo).ToLower()))
            .ToList(); // Materializamos a lista aqui para saber a quantidade

        if (fotos.Count == 0)
        {
            // Em um app desktop, você trocaria isso por um MessageBox ou Toast Notification
            Console.WriteLine("Nenhuma imagem suportada foi encontrada na pasta.");
            return;
        }

        // Task.Run joga a geração pesada do PDF para uma Thread paralela
        // O "await" avisa: "Pode liberar a tela do usuário, eu te chamo quando o PDF estiver pronto"
        await Task.Run(() =>
        {
            Document.Create(container =>
            {
                foreach (var foto in fotos)
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(2, Unit.Centimetre);
                        page.PageColor(Colors.White);

                        // QuestPDF cuida de todo o redimensionamento pra você
                        page.Content().AlignCenter().AlignMiddle().Image(foto);
                    });
                }
            })
            .GeneratePdf(caminhoSaidaPdf);
        });

        // O Toque Sênior: Abre o PDF automaticamente no leitor padrão do Windows (Edge, Adobe, etc)
        AbrirArquivoNoWindows(caminhoSaidaPdf);
    }

    private void AbrirArquivoNoWindows(string caminhoArquivo)
    {
        try
        {
            // Esse é o atalho moderno para mandar o sistema operacional se virar para abrir o arquivo
            Process.Start(new ProcessStartInfo(caminhoArquivo) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            // Sempre bom prever que o PC do usuário pode não ter leitor de PDF instalado
            Console.WriteLine($"O PDF foi salvo, mas não conseguimos abrir automaticamente: {ex.Message}");
        }
    }
}