using MauiAppMinhasCompras.Models;
using System.Collections.ObjectModel;

namespace MauiAppMinhasCompras.Views;

public partial class Relatorio : ContentPage
{
    // Lista que será exibida no ListView
    ObservableCollection<Produto> lista = new ObservableCollection<Produto>();

    public Relatorio()
    {
        InitializeComponent();
        lst_relatorio.ItemsSource = lista;
    }

    // Evento do botão "Filtrar"
    private async void OnFiltrarClicked(object sender, EventArgs e)
    {
        try
        {
            // Busca a data de inínio e final inseridas na tela de "Adicionar" do aplicativo
            DateTime inicio = dt_inicio.Date;
            DateTime fim = dt_fim.Date;

            // Por meio da condição  impede que a data final inserida pelo usuário seja menor do que a inicial (isso seria impossível na prática)
            if (fim < inicio)
            {
                await DisplayAlert("Erro", "A data final deve ser igual ou maior que a inicial.", "OK");
                return;
            }

            lista.Clear();

            // Busca todos os produtos do banco
            var produtos = await App.Db.GetAll();

            // Correção realizada por IA
            var filtrados = produtos
                .Where(p => p.DataCadastro.Date >= inicio.Date && p.DataCadastro.Date <= fim.Date)
                .OrderBy(p => p.DataCadastro) // opcional, ordena por data
                .ToList();

            // Adiciona os produtos filtrados à lista que alimenta o ListView e "adiciona" o produto na tela de vizualização "Relatório" filatrado pelo usuário
            filtrados.ForEach(p => lista.Add(p));

            // Mensagem se não houver produtos no período
            if (filtrados.Count == 0)
                await DisplayAlert("Ops", "Nenhum produto encontrado neste intervalo.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }
}