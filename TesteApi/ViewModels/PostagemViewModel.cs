using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using TesteApi.Models;
using TesteApi.Services;

namespace TesteApi.ViewModels
{
    public partial class PostagemViewModel : ObservableObject   
    {
        [ObservableProperty]
        string tituloDaPostagem;
        [ObservableProperty]
        List<Postagem> listaDePostagem;

        public ICommand BuscarPostagemCommand => new Command(
           () => getTituloDaPostagem()
           );

        public async void getTituloDaPostagem()
        {
          PostagemService postagemService = new PostagemService();
            ListaDePostagem = await postagemService.getPostagens();
            TituloDaPostagem = ListaDePostagem[0].Title;
        }
    }
}
