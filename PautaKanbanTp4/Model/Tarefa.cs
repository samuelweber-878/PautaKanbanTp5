namespace PautaKanbanTp4.Model;
using System.ComponentModel.DataAnnotations.Schema;
public class Tarefa
{
    public int Id { get; set; }
    public string Titulo { get; set; }
    public string Cliente { get; set; }
    public string Briefing { get; set; }
    public DateTime PrazoEntrega { get; set; }
    public DateTime DataCriacao { get; set; }
    public EtapaTarefa Etapa { get; set; }
    public PrioridadeTarefa? Prioridade { get; set; }
    
    public int? ResponsavelId { get; set; }
    [ForeignKey(nameof(ResponsavelId))]
    public Usuario? Responsavel { get; set; }
    
    public Tarefa(string titulo, string cliente, string briefing, DateTime prazoEntrega, PrioridadeTarefa? prioridade, int? responsavelId)
    {
        Titulo = titulo;
        Cliente = cliente;
        Briefing = briefing;
        PrazoEntrega = prazoEntrega;
        DataCriacao = DateTime.Today;
        Etapa = EtapaTarefa.Planejamento;
        Prioridade = prioridade;
        ResponsavelId = responsavelId;
    }
    
    public Tarefa()
    {
    }
    
    public void Editar(string titulo, string cliente, string briefing, DateTime prazoEntrega, PrioridadeTarefa? prioridade, int? responsavelId)
    {
        Titulo = titulo;
        Cliente = cliente;
        Briefing = briefing;
        PrazoEntrega = prazoEntrega;
        Prioridade = prioridade;
        ResponsavelId = responsavelId;
    }
    
    public void MoverPara(EtapaTarefa novaEtapa)
    {
        Etapa = novaEtapa;
    }
    
    public void AtribuirPara(int? responsavelId)
    {
        ResponsavelId = responsavelId;
    }
    
    public int CalcularDiasRestantes(DateTime hoje)
    {
        return (PrazoEntrega.Date - hoje.Date).Days;
    }
    
    public string GerarTextoPrazo(DateTime hoje)
    {
        if (Etapa == EtapaTarefa.Concluido)
        {
            return "Concluída";
        }

        int dias = CalcularDiasRestantes(hoje);

        return dias switch
        {
            0 => "Vence hoje",
            1 => "Falta 1 dia",
            > 1 => $"Faltam {dias} dias",
            -1 => "1 dia de atraso",
            _ => $"{-dias} dias de atraso"
        };
    }
}