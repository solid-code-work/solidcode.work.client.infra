using System;
using System.Threading.Tasks;

namespace solidcode.work.client.infra.Contracts;
public interface IFormStateAware
{
    bool HasUnsavedChanges { get; }
}
