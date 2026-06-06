using Microsoft.AspNetCore.Mvc.Rendering;
using System.Diagnostics;

namespace DataAndModels.AppData;

public class BasicDataItems
{
    // Active/Inactive --
    public static List<SelectListItem> ActiveInactiveList() => new List<SelectListItem>
    {
        new SelectListItem { Text = "Active", Value = "1" },
        new SelectListItem { Text = "Inactive", Value = "0" },
    };

    public static string GetActiveInactiveName(string activeInactiveValue)
    {
        var status = ActiveInactiveList().FirstOrDefault(ai => ai.Value == activeInactiveValue);
        return status != null ? status.Text : "Unknown Status";
    }

    // Gantry --
    public static List<SelectListItem> GantryList() => new List<SelectListItem> {
        new SelectListItem { Text = "JD-S", Value = "1" },
        new SelectListItem { Text = "JD-P", Value = "2" },
        new SelectListItem { Text = "DJ-P", Value = "3" },
        new SelectListItem { Text = "DJ-S", Value = "4" },
    };

    public static List<SelectListItem> GantryDirList() => new List<SelectListItem> {
        new SelectListItem { Text = "Jaipur-Delhi", Value = "UP" },
        new SelectListItem { Text = "Delhi-Jaipur", Value = "DOWN" },
    };

    public static List<SelectListItem> GantryTypeList() => new List<SelectListItem> {
        new SelectListItem { Text = "Primary", Value = "Primary" },
        new SelectListItem { Text = "Secondary", Value = "Secondary" },
    };

    public static string GetGantryName(string gantryValue)
    {
        var gantry = GantryList().FirstOrDefault(g => g.Value == gantryValue);
        return gantry != null ? gantry.Text : "Unknown Gantry";
    }

    // Lane --
    public static List<SelectListItem> LaneList() => new List<SelectListItem>
    {
        new SelectListItem { Text = "Lane-01", Value = "1" },
        new SelectListItem { Text = "Lane-02", Value = "2" },
        new SelectListItem { Text = "Lane-03", Value = "3" },
        new SelectListItem { Text = "Lane-04", Value = "4" },
        new SelectListItem { Text = "Lane-05", Value = "5" },
    };

    public static string GetLaneName(string laneValue)
    {
        var lane = LaneList().FirstOrDefault(l => l.Value == laneValue);
        return lane != null ? lane.Text : "Unknown Lane";
    }

    // CCH Class --
    public static List<SelectListItem> CCHClassList() => new List<SelectListItem>
    {
        new SelectListItem { Text = "Bike", Value = "0" },
        new SelectListItem { Text = "Car/Jeep/Van", Value = "1" },
        new SelectListItem { Text = "LCV/Mini Bus", Value = "2" },
        new SelectListItem { Text = "Bus/Truck", Value = "3" },
        new SelectListItem { Text = "Truck 3-Axles", Value = "4" },
        new SelectListItem { Text = "MAV 4-6 Axles", Value = "5" },
        new SelectListItem { Text = "Oversized Vehicle", Value = "6" },
        new SelectListItem { Text = "Two Wheeler/Auto", Value = "7" },
        new SelectListItem { Text = "Tractor", Value = "8" }
    };

    public static string GetCCHClassName(string cchClassValue)
    {
        var cchClass = CCHClassList().FirstOrDefault(c => c.Value == cchClassValue);
        return cchClass != null ? cchClass.Text : "Unknown CCH Class";
    }

    public static List<SelectListItem> VehRegisteredList() => new List<SelectListItem>
    {
        new SelectListItem { Text = "Registered", Value = "registered" },
        new SelectListItem { Text = "Not-Registered", Value = "not-registered" },
    };

    public static List<SelectListItem> TagStatusList() => new List<SelectListItem>
    {
        new SelectListItem { Text = "Active", Value = "A" },
        new SelectListItem { Text = "In-Active", Value = "I" },
    };

    public static List<SelectListItem> BlacklistStatusList() => new List<SelectListItem>
    {
        new SelectListItem { Text = "Blacklist", Value = "1" },
        new SelectListItem { Text = "Whitelist", Value = "0" },
    };
    // User Group --
    public static List<SelectListItem> UserGroupList() => new List<SelectListItem> {
        //new SelectListItem { Text = "Admin", Value = "101" },
        new SelectListItem { Text = "Auditor", Value = "102" },
    };
}
