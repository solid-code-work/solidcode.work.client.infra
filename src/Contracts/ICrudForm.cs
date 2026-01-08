using System;

namespace solidcode.work.client.infra.Contracts;

public interface ICrudForm :
    ISaveable,
    IDeletable,
    IRefreshable
{
}

