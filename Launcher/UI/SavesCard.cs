using Android.Content;
using Android.Views;
using Android.Widget;

namespace Launcher.UI;

public class SavesCard : InfoCard
{
    readonly TextView _status;

    public SavesCard(Context context) : base(context)
    {
        _status = AddHeader("Saves");
        AddDivider();
        AddTextLine("Back up your farms to any folder or storage app, or restore them from a Saves*.zip.");

        var actions = new LinearLayout(Context) { Orientation = Orientation.Horizontal };
        actions.SetGravity(GravityFlags.CenterHorizontal);
        actions.SetPadding(0, UI.Dp(Context, 16), 0, 0);

        actions.AddView(CreateActionButton("Export", SaveManager.OnClickExportSaves, primary: true),
            new LinearLayout.LayoutParams(
                ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent)
            {
                RightMargin = UI.Dp(Context, 8)
            });
        actions.AddView(CreateActionButton("Import", (sender, e) => SaveManager.OnClickImportSaveZip(Refresh), primary: false));
        Content.AddView(actions);

        Refresh();
    }

    void Refresh()
    {
        var farmCount = SaveManager.GetFarmCount();
        SetStatus(_status, farmCount > 0, farmCount == 1 ? "1 Farm" : $"{farmCount} Farms", "No Saves");
    }
}
