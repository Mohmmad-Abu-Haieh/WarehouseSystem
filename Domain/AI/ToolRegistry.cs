using Domain.AI.Models;

namespace Domain.AI;

public static class ToolRegistry
{
    public static IReadOnlyList<ToolDefinition> GetToolsForRole(string role)
    {
        return AllTools.Where(t => t.AllowedRoles.Contains(role, StringComparer.OrdinalIgnoreCase)).ToList();
    }

    public static ToolDefinition GetTool(string name)
    {
        return AllTools.FirstOrDefault(t => t.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    public static bool RequiresConfirmation(string toolName)
    {
        return GetTool(toolName)?.RequiresConfirmation ?? true;
    }

    public static bool IsAllowed(string role, string toolName)
    {
        var tool = GetTool(toolName);
        return tool != null && tool.AllowedRoles.Contains(role, StringComparer.OrdinalIgnoreCase);
    }

    private static readonly List<ToolDefinition> AllTools = new()
    {
        ReadTool("get_items",
            "Search and list inventory items (products). In this system, users may refer to items as products or orders.",
            new
            {
                type = "object",
                properties = new
                {
                    keyword = new { type = "string", description = "Optional search keyword for item name" },
                    limit = new { type = "integer", description = "Maximum number of items to return", @default = 10 }
                }
            }),

        ReadTool("get_item_details",
            "Get details of a specific inventory item by id or name.",
            new
            {
                type = "object",
                properties = new
                {
                    itemId = new { type = "string", description = "Item GUID" },
                    itemName = new { type = "string", description = "Item name if id is unknown" }
                }
            }),

        ReadTool("get_warehouses",
            "List warehouses in the system.",
            new
            {
                type = "object",
                properties = new
                {
                    keyword = new { type = "string", description = "Optional warehouse name filter" },
                    limit = new { type = "integer", description = "Maximum number of warehouses", @default = 10 }
                }
            }),

        ReadTool("get_warehouse_details",
            "Get details of a warehouse by id or name.",
            new
            {
                type = "object",
                properties = new
                {
                    warehouseId = new { type = "string", description = "Warehouse GUID" },
                    warehouseName = new { type = "string", description = "Warehouse name if id is unknown" }
                }
            }),

        ReadTool("get_warehouse_inventory",
            "List inventory items stored in a specific warehouse.",
            new
            {
                type = "object",
                properties = new
                {
                    warehouseId = new { type = "string", description = "Warehouse GUID" },
                    warehouseName = new { type = "string", description = "Warehouse name if id is unknown" },
                    keyword = new { type = "string", description = "Optional item name filter" },
                    limit = new { type = "integer", description = "Maximum items to return", @default = 10 }
                }
            }),

        ReadTool("get_dashboard_summary",
            "Get warehouse inventory counts summary for dashboard.",
            new { type = "object", properties = new { } }),

        ReadTool("get_inventory_summary",
            "Get top high and low quantity inventory items.",
            new { type = "object", properties = new { } }),

        MutatingTool("create_item",
            "Create a new inventory item in a warehouse. Use when user asks to add stock, create purchase/inventory request, or add products.",
            new
            {
                type = "object",
                properties = new
                {
                    itemName = new { type = "string", description = "Item/product name" },
                    quantity = new { type = "integer", description = "Quantity to add" },
                    warehouseName = new { type = "string", description = "Target warehouse name" },
                    warehouseId = new { type = "string", description = "Target warehouse GUID if known" },
                    skuCode = new { type = "string", description = "Optional SKU code" },
                    costPrice = new { type = "number", description = "Cost price, default 1 if not provided" },
                    msrpPrice = new { type = "number", description = "MSRP price, default 0 if not provided" }
                },
                required = new[] { "itemName", "quantity" }
            },
            "Admin", "Management"),

        MutatingTool("update_item",
            "Update an existing inventory item.",
            new
            {
                type = "object",
                properties = new
                {
                    itemId = new { type = "string", description = "Item GUID" },
                    itemName = new { type = "string", description = "Current or new item name for lookup" },
                    newItemName = new { type = "string", description = "New item name" },
                    quantity = new { type = "integer", description = "New quantity" },
                    skuCode = new { type = "string", description = "New SKU code" },
                    costPrice = new { type = "number", description = "New cost price" },
                    msrpPrice = new { type = "number", description = "New MSRP price" },
                    warehouseName = new { type = "string", description = "Move item to this warehouse" }
                }
            },
            "Admin", "Management"),

        MutatingTool("delete_item",
            "Soft-delete an inventory item.",
            new
            {
                type = "object",
                properties = new
                {
                    itemId = new { type = "string", description = "Item GUID" },
                    itemName = new { type = "string", description = "Item name if id is unknown" }
                }
            },
            "Admin"),

        MutatingTool("create_warehouse",
            "Create a new warehouse.",
            new
            {
                type = "object",
                properties = new
                {
                    name = new { type = "string", description = "Warehouse name" },
                    address = new { type = "string", description = "Warehouse address" },
                    city = new { type = "string", description = "City" },
                    countryName = new { type = "string", description = "Country name" }
                },
                required = new[] { "name", "address", "city" }
            },
            "Admin", "Management"),

        MutatingTool("update_warehouse",
            "Update an existing warehouse.",
            new
            {
                type = "object",
                properties = new
                {
                    warehouseId = new { type = "string", description = "Warehouse GUID" },
                    warehouseName = new { type = "string", description = "Current warehouse name for lookup" },
                    name = new { type = "string", description = "New warehouse name" },
                    address = new { type = "string", description = "New address" },
                    city = new { type = "string", description = "New city" },
                    countryName = new { type = "string", description = "New country name" }
                }
            },
            "Admin", "Management"),

        MutatingTool("delete_warehouse",
            "Soft-delete a warehouse.",
            new
            {
                type = "object",
                properties = new
                {
                    warehouseId = new { type = "string", description = "Warehouse GUID" },
                    warehouseName = new { type = "string", description = "Warehouse name if id is unknown" }
                }
            },
            "Admin"),

        ReadTool("get_users",
            "List system users. Admin only.",
            new
            {
                type = "object",
                properties = new
                {
                    keyword = new { type = "string", description = "Optional search keyword" },
                    limit = new { type = "integer", description = "Maximum users to return", @default = 10 }
                }
            },
            "Admin"),

        ReadTool("get_user_details",
            "Get details of a user by id or email. Admin only.",
            new
            {
                type = "object",
                properties = new
                {
                    userId = new { type = "string", description = "User GUID" },
                    email = new { type = "string", description = "User email if id is unknown" }
                }
            },
            "Admin")
    };

    private static ToolDefinition ReadTool(string name, string description, object schema, params string[] roles)
    {
        return new ToolDefinition
        {
            Name = name,
            Description = description,
            ParametersSchema = schema,
            RequiresConfirmation = false,
            AllowedRoles = roles.Length > 0 ? roles : new[] { "Admin", "Management", "Auditor" }
        };
    }

    private static ToolDefinition MutatingTool(string name, string description, object schema, params string[] roles)
    {
        return new ToolDefinition
        {
            Name = name,
            Description = description,
            ParametersSchema = schema,
            RequiresConfirmation = true,
            AllowedRoles = roles
        };
    }
}
