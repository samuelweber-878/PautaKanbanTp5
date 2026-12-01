using Microsoft.EntityFrameworkCore;
using PautaKanbanTp4.Data;
using PautaKanbanTp4.Model;

namespace PautaKanbanTp4.Services;

public class PautaService
{
    private readonly Contexto _context;

    public PautaService(Contexto context)
    {
        _context = context;
    }
    
    private List<EtapaTarefa> _etapas = new List<EtapaTarefa>
    {
        EtapaTarefa.Planejamento, EtapaTarefa.Criacao, EtapaTarefa.Aprovacao, EtapaTarefa.Concluido
    };

    public List<EtapaTarefa> ListarEtapas()
    {
        return _etapas;
    }

    public string GerarNomeEtapaAcentuado(EtapaTarefa etapa)
    {
        return etapa switch
        {
            EtapaTarefa.Aprovacao => "Aprovação",
            EtapaTarefa.Criacao => "Criação",
            EtapaTarefa.Concluido => "Concluído",
            _ => "Planejamento"
        };
    }
    
    public string GerarNomePrioridadeAcentuado(PrioridadeTarefa prioridade)
    {
        if (prioridade == PrioridadeTarefa.Media)
        {
            return "Média";
        }
        return prioridade.ToString();
    }

    public string GerarCorPrioridade(PrioridadeTarefa prioridade)
    {
        return prioridade switch
        {
            PrioridadeTarefa.Baixa => "bg-success",
            PrioridadeTarefa.Media => "bg-warning text-dark",
            PrioridadeTarefa.Alta => "bg-danger",
            _ => "bg-success"
        };
    }
    
    private bool ValidarPrazo(DateTime prazoEntrega)
    {
        if (prazoEntrega.Date < DateTime.Today)
        {
            return false;
        }
        return true;
    }
    
    public bool CriarTarefa(
        string titulo, string cliente, string briefing, DateTime prazoEntrega, PrioridadeTarefa? prioridade, int? responsavelId)
    {
        if (!ValidarPrazo(prazoEntrega))
        {
            return false;
        }

        Tarefa tarefa = new Tarefa(titulo, cliente, briefing, prazoEntrega, prioridade, responsavelId);
        _context.Tarefas.Add(tarefa);
        _context.SaveChanges();
        return true;
    }
    
    public List<Tarefa> MontarColuna(EtapaTarefa etapa)
    {
        return _context.Tarefas
            .Include(t => t.Responsavel)
            .Where(t => t.Etapa == etapa)
            .ToList()
            .OrderBy(t => t.PrazoEntrega)
            .ThenByDescending(t => t.Prioridade)
            .ToList();
    }
    
    public Tarefa? BuscarTarefa(int id)
    {
        return _context.Tarefas
            .Include(t => t.Responsavel)
            .FirstOrDefault(t => t.Id == id);
    }
    
    public void EditarTarefa(int id, string titulo, string cliente, string briefing, DateTime prazoEntrega, PrioridadeTarefa? prioridade, int? responsavelId)
    {
        Tarefa? tarefa = BuscarTarefa(id);

        if (tarefa == null)
        {
            throw new TarefaNaoEncontrada();
        }
        if (prazoEntrega.Date != tarefa.PrazoEntrega.Date && !ValidarPrazo(prazoEntrega))
        {
            throw new PrazoInvalido();
        }

        tarefa.Editar(titulo, cliente, briefing, prazoEntrega, prioridade, responsavelId);
        _context.SaveChanges();
    }
    
    public bool MoverTarefa(int id, EtapaTarefa novaEtapa)
    {
        Tarefa? tarefa = BuscarTarefa(id);

        if (tarefa == null)
        {
            return false;
        }

        tarefa.MoverPara(novaEtapa);
        _context.SaveChanges();
        return true;
    }
    
    public bool ExcluirTarefa(int id)
    {
        Tarefa? tarefa = BuscarTarefa(id);

        if (tarefa == null)
        {
            return false;
        }

        _context.Tarefas.Remove(tarefa);
        _context.SaveChanges();
        return true;
    }
}