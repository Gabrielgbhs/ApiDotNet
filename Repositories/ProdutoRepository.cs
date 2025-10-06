using LojaApi.Entities;

namespace LojaApi.Repositories
{
    public static class ProdutoRepository
    {
        private static List<Produto> _produtos = new List<Produto>
        {
            new Produto { Id = 1, Nome = "Teclado", Valor = 20.0m, Descricao = "Teclado para digitar", Estoque = 5 },
            new Produto { Id = 2, Nome = "Mouse", Valor = 30.0m, Descricao = "Mouse para clicar", Estoque = 5  },
            new Produto { Id = 3, Nome = "HeadSet", Valor = 20.0m, Descricao = "HeadSet para ouvir", Estoque = 5  }
        };

        private static int _nextId = 4;// Variável para gerenciar o próximo ID 

        // Implementação dos métodos CRUD 

        // 1. Read (Ler Todos) 
        public static List<Produto> GetAll()
        {
            return _produtos;
        }

        // 2. Read (Ler por ID) 
        public static Produto? GetById(int id)
        {
            // Retorna o primeiro cliente com o ID, ou null se não encontrar 
            return _produtos.FirstOrDefault(c => c.Id == id);
        }
        
         // 3. Create (Criar) 
        public static Produto Add(Produto novoProduto)
        {
            novoProduto.Id = _nextId++; // Atribui o próximo ID 
            _produtos.Add(novoProduto);
            return novoProduto;
        }

        // 4. Update (Substituir/Completo) 
        public static Produto? Update(int id, Produto produtoAtualizado)
        {
            var produtoExistente = _produtos.FirstOrDefault(c => c.Id == id);

            if (produtoExistente == null)
            {
                return null; // Não encontrou para atualizar 
            }

            // O PUT (Update) substitui os campos 
            produtoExistente.Nome = produtoAtualizado.Nome;
            produtoExistente.Descricao = produtoAtualizado.Descricao;
            produtoExistente.Valor = produtoAtualizado.Valor;
            produtoExistente.Estoque = produtoAtualizado.Estoque;// Assume-se que todos os outros campos vieram

            return produtoExistente;
        }

        // 5. Delete (Excluir) 
        public static bool Delete(int id)
        {
            var produtoParaDeletar = _produtos.FirstOrDefault(c => c.Id == id);

            if (produtoParaDeletar == null)
            {
                return false; // Não encontrou para deletar 
            }

            _produtos.Remove(produtoParaDeletar);
            return true;
        }
    }
}


