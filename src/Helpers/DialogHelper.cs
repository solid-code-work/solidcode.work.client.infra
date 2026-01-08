using System.Windows.Forms;

namespace solidcode.work.client.infra.Helpers;

public static class DialogHelper
{
    public static bool Confirm(string message)
        => MessageBox.Show(message, "Confirm",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) == DialogResult.Yes;
}
