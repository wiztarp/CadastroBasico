using CadastroBasico.Model;
using CadastroBasico.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroBasico.Controllers
{
    public class PessoaController
    {
        private readonly PessoaService _service;

        public PessoaController(PessoaService service)
        {
            _service = service;
        }

        public Pessoa Cadastrar(string nome, int idade, string cpf)
        {
            return _service.Cadastrar(nome, idade, cpf);
        }

        public List<Pessoa> Listar()
        {
            return _service.Listar();
        }

        public void Excluir(int id)
        {
            _service.Excluir(id);
        }

        public Pessoa Editar(int id, string novoNome, int novaIdade, string novoCpf)
        {
            return _service.Editar(id, novoNome, novaIdade, novoCpf);
        }

        public Pessoa BuscarPorId(int id)
        {
            return _service.BuscarPorId(id);
        }

    }
}
