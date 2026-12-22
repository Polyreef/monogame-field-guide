// [snippet:Using]
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content.Pipeline;
using Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler;
// [/snippet:Using]

// [snippet:Content]
/// <summary>A level while it is being built. Only the builder uses this
/// class.</summary>
public class LevelContent
{
    public int Columns, Rows;
    public short[] Tiles = [];     // one per tile, row by row; -1 means empty
    public Point PlayerStart;      // in tiles
}
// [/snippet:Content]

// [snippet:Importer]
/// <summary>Reads a .level file. It only reads: the processor checks and
/// converts.</summary>
[ContentImporter(new[] { ".level" }, DisplayName = "Level Importer",
    DefaultProcessor = nameof(LevelProcessor))]
public class LevelImporter : ContentImporter<string[]>
{
    public override string[] Import(string filename, ContentImporterContext context)
    {
        return File.ReadAllLines(filename);
    }
}
// [/snippet:Importer]

// [snippet:Processor]
[ContentProcessor(DisplayName = "Level Processor")]
public class LevelProcessor : ContentProcessor<string[], LevelContent>
{
    // The builder stores this with every level it builds. Write it with =>:
    // "{ get; set; } = ..." is overwritten by the base class's constructor.
    public override string Version => "1";

    // A setting that build rules can change.
    public int MaxColumns { get; set; } = 256;

    private static readonly Dictionary<char, short> Legend = new()
    {
        ['G'] = 0, ['D'] = 1, ['B'] = 2, ['S'] = 3, ['P'] = 4, ['C'] = 5, ['^'] = 6,
    };

    public override LevelContent Process(string[] lines,
        ContentProcessorContext context)
    {
        // Blank lines at the end of the file don't count.
        int rows = lines.Length;
        while (rows > 0 && lines[rows - 1].Trim().Length == 0)
            rows--;
        if (rows == 0)
            throw Error(context, "The level is empty.");

        int columns = lines[0].Length;
        if (columns > MaxColumns)
            throw Error(context, $"The level is {columns} tiles wide; "
                + $"the most allowed is {MaxColumns}.");

        var level = new LevelContent
        {
            Columns = columns,
            Rows = rows,
            Tiles = new short[columns * rows],
            PlayerStart = new Point(-1, -1),
        };

        for (int row = 0; row < rows; row++)
        {
            string line = lines[row];
            if (line.Length != columns)
                throw Error(context, $"Row {row + 1} is {line.Length} tiles wide, "
                    + $"but the first row is {columns}.");

            for (int column = 0; column < columns; column++)
            {
                char c = line[column];
                short tile = -1;
                if (c == '@')
                {
                    if (level.PlayerStart.X >= 0)
                        throw Error(context, $"Row {row + 1}, column {column + 1}: "
                            + "a second start (@). There can only be one.");
                    level.PlayerStart = new Point(column, row);
                }
                else if (c != '.' && !Legend.TryGetValue(c, out tile))
                {
                    throw Error(context, $"Row {row + 1}, column {column + 1}: "
                        + $"unknown tile '{c}'.");
                }
                level.Tiles[row * columns + column] = tile;
            }
        }

        if (level.PlayerStart.X < 0)
            throw Error(context, "The level has no start (@).");

        context.Logger.Log($"Level: {columns} x {rows} tiles");
        return level;
    }

    // Throwing this stops the build of this file, with the file's name and the
    // message. Say where the problem is in the message: that's all you'll see.
    private static InvalidContentException Error(ContentProcessorContext context,
        string message) => new(message, context.SourceIdentity);
}
// [/snippet:Processor]

// [snippet:Writer]
/// <summary>Writes a LevelContent into the built .xnb file.</summary>
[ContentTypeWriter]
public class LevelWriter : ContentTypeWriter<LevelContent>
{
    protected override void Write(ContentWriter output, LevelContent level)
    {
        output.Write(level.Columns);
        output.Write(level.Rows);
        output.Write(level.PlayerStart.X);
        output.Write(level.PlayerStart.Y);
        foreach (short tile in level.Tiles)
            output.Write(tile);
    }

    // Which class reads this in the game, and which class it makes:
    // "Namespace.ClassName, AssemblyName". The assembly name is set in
    // Resources/Identity.props.
    public override string GetRuntimeReader(TargetPlatform targetPlatform)
        => "PixelQuest.LevelReader, PixelQuest";

    public override string GetRuntimeType(TargetPlatform targetPlatform)
        => "PixelQuest.Level, PixelQuest";
}
// [/snippet:Writer]
