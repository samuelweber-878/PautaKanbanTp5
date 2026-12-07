using Microsoft.EntityFrameworkCore;
using PautaKanbanTp5.Data;
using PautaKanbanTp5.Model;

namespace PautaKanbanTp5.Services;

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
    
    public async Task CriarTarefaAsync(
        string titulo, string cliente, string briefing, DateTime prazoEntrega, PrioridadeTarefa? prioridade, int? responsavelId)
    {
        if (!ValidarPrazo(prazoEntrega))
        {
            throw new PrazoInvalido();
        }

        Tarefa tarefa = new Tarefa(titulo, cliente, briefing, prazoEntrega, prioridade, responsavelId);
        await _context.Tarefas.AddAsync(tarefa);
        await _context.SaveChangesAsync();
    }
    
    public async Task<List<Model.Tarefa>> ListarTarefasAsync()
    {
        List<Model.Tarefa> tarefas = await _context.Tarefas
            .Include(t => t.Responsavel)
            .ToListAsync();

        return tarefas
            .OrderBy(t => t.PrazoEntrega)
            .ThenByDescending(t => t.Prioridade)
            .ToList();
    }
    
    public async Task<Tarefa?> BuscarTarefaAsync(int id)
    {
        return await _context.Tarefas
            .Include(t => t.Responsavel)
            .FirstOrDefaultAsync(t => t.Id == id);
    }
    
    public async Task EditarTarefaAsync(int id, string titulo, string cliente, string briefing, DateTime prazoEntrega, PrioridadeTarefa? prioridade, int? responsavelId)
    {
        Tarefa? tarefa = await BuscarTarefaAsync(id);

        if (tarefa == null)
        {
            throw new TarefaNaoEncontrada();
        }
        if (prazoEntrega.Date != tarefa.PrazoEntrega.Date && !ValidarPrazo(prazoEntrega))
        {
            throw new PrazoInvalido();
        }

        tarefa.Editar(titulo, cliente, briefing, prazoEntrega, prioridade, responsavelId);
        await _context.SaveChangesAsync();
    }
    
    public async Task MoverTarefaAsync(int id, EtapaTarefa novaEtapa)
    {
        Tarefa? tarefa = await BuscarTarefaAsync(id);

        if (tarefa == null)
        {
            throw new TarefaNaoEncontrada();
        }

        tarefa.MoverPara(novaEtapa);
        await _context.SaveChangesAsync();
    }
    
    public async Task ExcluirTarefaAsync(int id)
    {
        Tarefa? tarefa = await BuscarTarefaAsync(id);

        if (tarefa == null)
        {
            throw new TarefaNaoEncontrada();
        }

        _context.Tarefas.Remove(tarefa);
        await _context.SaveChangesAsync();
    }
}