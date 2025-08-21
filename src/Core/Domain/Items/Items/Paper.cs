using Domain.Common;
using Domain.Common.Contracts.Creatures;
using Domain.Common.Contracts.Items;
using Domain.Common.Contracts.Items.Types;
using Domain.Common.Item;
using Domain.Common.Location.Structs;
using Domain.Common.Results;
using Domain.Items.Bases;
using Domain.Common.Helpers;

namespace Domain.Items.Items;

public class Paper : BaseItem, IReadable
{
    public Paper(IItemType metadata, Location location) : base(metadata, location)
    {
    }

    public string Text => Attributes.GetAttribute(ItemAttribute.Text);
    public ushort MaxLength => Metadata.Attributes.GetAttribute<ushort>(ItemTypeAttribute.MaxLength);
    public bool CanWrite => Metadata.Attributes.GetAttribute<byte>(ItemTypeAttribute.Writeable) == 1;

    public string
        WrittenBy { get; private set; } //todo: change to id and then query the database to get the current name

    public DateTime? WrittenOn { get; set; }

    public Result Write(string text, IPlayer writtenBy)
    {
        if (!CanWrite) return Result.Fail(InvalidOperation.NotPossible);

        if (text.IsNull()) return Result.Success;

        if (text.Length > MaxLength) return Result.Fail(InvalidOperation.NotPossible);

        Attributes.SetAttribute(ItemAttribute.Text, text);
        WrittenBy = writtenBy.Name;
        WrittenOn = DateTime.Now;
        return Result.Success;
    }

    public void Use(IPlayer usedBy)
    {
        usedBy.Read(this);
    }

    public static bool IsApplicable(IItemType type)
    {
        return type.Group == ItemGroup.Paper ||
               type.Attributes.HasAttribute(ItemTypeAttribute.Text) ||
               (type.Attributes.GetAttribute(ItemTypeAttribute.Type)
                   ?.Equals("paper", StringComparison.InvariantCultureIgnoreCase) ?? false);
    }
}