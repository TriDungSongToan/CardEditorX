using CardEditor.Models;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace CardEditor.Interfaces
{
    public interface IScriptCardInterface
    {
        Task<(List<ScriptCandidate> list, string error)> BuildListRootAsync(ScriptRequest req);
        Task<List<ScriptCandidate>> BuildListDSAsync(ScriptRequest req);
        Task<(List<ScriptCandidate> listRoot, string error)> CreateScriptFileAsync(
            ScriptRequest req, List<ScriptCandidate> listRoot, string copyFrom = null);
    }
}
