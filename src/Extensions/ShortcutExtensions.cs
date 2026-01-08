using System;
using System.Windows.Forms;
namespace solidcode.work.client.infra.Extensions;
public static class ShortcutExtensions
{
    public static void RegisterCrudShortcuts(
        this Form form,
        Action save,
        Action refresh)
    {
        form.KeyPreview = true;
        form.KeyDown += (_, e) =>
        {
            if (e.Control && e.KeyCode == Keys.S) save();
            if (e.KeyCode == Keys.F5) refresh();
        };
    }
}
