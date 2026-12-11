using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.ApplicationInsights;
using System.Net.Sockets;

// page model

namespace BPCalculator.Pages
{
    public class BloodPressureModel : PageModel
    {
        //Adding this to allow telemetry to have functionality
        private readonly TelemetryClient _telemetryClient;
        public BloodPressureModel(TelemetryClient telemetryClient = null)
        {
            _telemetryClient = telemetryClient;
        }

        [BindProperty]                              // bound on POST
        public BloodPressure BP { get; set; }

        // setup initial data
        public void OnGet()
        {
            BP = new BloodPressure() { Systolic = 100, Diastolic = 60 };
        }

        // POST, validate
        public IActionResult OnPost()
        {
            // extra validation
            if (!(BP.Systolic > BP.Diastolic))
            {
                ModelState.AddModelError("", "Systolic must be greater than Diastolic");
            }
            
            //Here we can use it make events
            if(ModelState.IsValid)
            {
                _telemetryClient?.TrackEvent("SuccessfulCalculation");
            }
            else
            {
                _telemetryClient?.TrackEvent("UnsuccessfulCalculation");
            }
            return Page();
        }
    }
}