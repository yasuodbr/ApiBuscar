using System.Text.Json;
using TesteApi.Models;

namespace TesteApi.Services
{
    public class PostagemService
    {
        //url
        //http
        //método
        //response
        //postagem
        //JSON

        HttpClient client;
        List<Postagem> postagens;
        JsonSerializerOptions options;

        public PostagemService()
        { 
            client = new HttpClient();
            options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };
        }
        // palavrinha reservada async
        public async Task<List<Postagem>> getPostagens()
        {
            /*
                1: ter a url de destino
                2: PEDIR O RECURSO - fazer uma Requisição para a API
                3: Checar se o dado é válido OU se existe o dado
                4: SE deu certo -> desserealização de objetos  JSON -> CS
                5: Retornar a resposta ao "controller"
             */
            string url = "https://jsonplaceholder.typicode.com/posts";
            // api req
            // esperar a resposta
            HttpResponseMessage response = await this.client.GetAsync(url);

            // validar
            if (response.IsSuccessStatusCode)
            {
                var jsonResponse = await response.Content.ReadAsStringAsync();
                postagens = 
                        JsonSerializer.Deserialize<List<Postagem>>(jsonResponse, options);
                return postagens;
            }
            
            return new List<Postagem>();
        }

    }
}
