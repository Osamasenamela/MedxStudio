namespace MedxStudio.ViewModels.Analytics
{
    public class AnalyticsDashboardViewModel
    {
        public int TotalPatients { get; set; }
        public int TotalEligibilityChecks { get; set; }
        public int SuccessfulEligibilityChecks { get; set; }
        public double AverageResponseTime { get; set; }
        public List<MedicalAidSchemeStats> TopMedicalAidSchemes { get; set; } = new();
        public decimal MonthlyRevenue { get; set; }
        public decimal CostSavings { get; set; }
        public double SuccessRate => TotalEligibilityChecks > 0 ? (double)SuccessfulEligibilityChecks / TotalEligibilityChecks * 100 : 0;
    }

    public class MedicalAidSchemeStats
    {
        public string SchemeName { get; set; } = "";
        public int CheckCount { get; set; }
        public int SuccessCount { get; set; }
        public double SuccessRate => CheckCount > 0 ? (double)SuccessCount / CheckCount * 100 : 0;
    }

    public class CompetitiveAnalysisViewModel
    {
        public SystemComparison OurSystem { get; set; } = new();
        public List<SystemComparison> Competitors { get; set; } = new();
    }

    public class SystemComparison
    {
        public string Name { get; set; } = "";
        public decimal MonthlyCost { get; set; }
        public List<string> Features { get; set; } = new();
        public string ResponseTime { get; set; } = "";
        public string Uptime { get; set; } = "";
        public string Support { get; set; } = "";
    }

    public class CostSavingsViewModel
    {
        public int ManualCallsEliminated { get; set; }
        public double TimeSavedPerDay { get; set; } // hours
        public decimal MonthlyCostSavings { get; set; }
        public decimal ROI { get; set; } // Return on Investment percentage
    }
}
