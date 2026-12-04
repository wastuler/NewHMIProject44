#region Using directives
using FTOptix.HMIProject;
using FTOptix.NetLogic;
using FTOptix.UI;
using UAManagedCore;
#endregion

public class CreateTestScreen : BaseNetLogic
{
    [ExportMethod]
    public void CreateTestScreenMethod()
    {
        var screens = Project.Current.Get("UI/Screens");

        if (screens == null)
        {
            Log.Error(
                "CreateTestScreen",
                "UI/Screens could not be found.");

            return;
        }

        // Prevent duplicate TestScreen
        var existing =
            Project.Current.Get("UI/Screens/TestScreen");

        if (existing != null)
        {
            Log.Error(
                "CreateTestScreen",
                "TestScreen already exists. Delete it first.");

            return;
        }


        //---------------------------------------------------------
        // Create Screen
        //---------------------------------------------------------

        var screen =
            InformationModel.Make<Screen>("TestScreen");

        screen.Width = 1920;
        screen.Height = 1080;


        //---------------------------------------------------------
        // Create the four rectangles
        //---------------------------------------------------------

        var rectangle1 = CreateRectangle(
            "Rectangle1",
            "PURPLE",
            100,
            100,
            300,
            200,
            0xff7b3fe4);

        var rectangle2 = CreateRectangle(
            "Rectangle2",
            "TEAL",
            450,
            100,
            300,
            200,
            0xff00a3a3);

        var rectangle3 = CreateRectangle(
            "Rectangle3",
            "YELLOW",
            100,
            350,
            300,
            200,
            0xfff5c400);

        var rectangle4 = CreateRectangle(
            "Rectangle4",
            "NAVY",
            450,
            350,
            300,
            200,
            0xff1f3a93);


        //---------------------------------------------------------
        // Build complete screen in memory
        //---------------------------------------------------------

        screen.Add(rectangle1);
        screen.Add(rectangle2);
        screen.Add(rectangle3);
        screen.Add(rectangle4);


        //---------------------------------------------------------
        // Add completed Screen to project
        //---------------------------------------------------------

        screens.Add(screen);

        Log.Info(
            "CreateTestScreen",
            "TestScreen created successfully.");
    }


    //-------------------------------------------------------------
    // Create Rectangle
    //-------------------------------------------------------------

    private Rectangle CreateRectangle(
        string name,
        string text,
        float left,
        float top,
        float width,
        float height,
        uint argbColor)
    {
        var rectangle =
            InformationModel.Make<Rectangle>(name);

        rectangle.LeftMargin = left;
        rectangle.TopMargin = top;

        rectangle.Width = width;
        rectangle.Height = height;


        //---------------------------------------------------------
        // Rectangle FillColor
        //---------------------------------------------------------

        var fillColor =
            InformationModel.MakeVariable(
                "FillColor",
                FTOptix.Core.DataTypes.Color);

        fillColor.Value = argbColor;

        rectangle.Add(fillColor);


        //---------------------------------------------------------
        // Create centered Label
        //---------------------------------------------------------

        var label =
            InformationModel.Make<Label>("Label");


        //---------------------------------------------------------
        // Fill the label across the entire rectangle
        //---------------------------------------------------------

        label.Width = width;
        label.Height = height;

        label.LeftMargin = 0;
        label.TopMargin = 0;


        //---------------------------------------------------------
        // Text
        //---------------------------------------------------------

        label.Text = text;


        //---------------------------------------------------------
        // Center text horizontally and vertically
        //---------------------------------------------------------

        label.TextHorizontalAlignment =
            TextHorizontalAlignment.Center;

        label.TextVerticalAlignment =
            TextVerticalAlignment.Center;


        //---------------------------------------------------------
        // Font
        //---------------------------------------------------------

        label.FontSize = 20;

        label.FontWeight =
            FontWeight.Bold;


        //---------------------------------------------------------
        // Add label inside Rectangle
        //---------------------------------------------------------

        rectangle.Add(label);

        return rectangle;
    }
}
