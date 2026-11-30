
namespace Produtos.Domain.Entidades;

public class Produto
{
    private Produto()
    {
    }

    public Guid Id { get; private set; }

    public string Codigo { get; private set; } = string.Empty;

    public string Descricao { get; private set; } = string.Empty;

    public string Unidade { get; private set; } = string.Empty;

    public decimal PrecoCusto { get; private set; }

    public decimal PrecoVenda { get; private set; }

    public decimal EstoqueAtual { get; private set; }

    public decimal EstoqueMinimo { get; private set; }

    public bool Ativo { get; private set; }

    public DateTime DataCadastro { get; private set; }

    public DateTime? DataAlteracao { get; private set; }

    public bool EstoqueBaixo => EstoqueAtual <= EstoqueMinimo;

    public decimal MargemLucro => PrecoVenda - PrecoCusto;

    public void AtualizarEstoque(decimal quantidade)
    {
        EstoqueAtual += quantidade;
        DataAlteracao = DateTime.Now;
    }

    public void Ativar()
    {
        Ativo = true;
        DataAlteracao = DateTime.Now;
    }

    public void Inativar()
    {
        Ativo = false;
        DataAlteracao = DateTime.Now;
    }
}

