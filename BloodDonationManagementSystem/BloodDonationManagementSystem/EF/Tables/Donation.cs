using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;

namespace BloodDonationManagementSystem.EF.Tables;

public partial class Donation
{
    public int DonationId { get; set; }

    public int DonorId { get; set; }

    public string DonationDate { get; set; } = null!;

    public int VolumeMl { get; set; } 

    public string CampName { get; set; } = null!;

    [ValidateNever]
    public virtual Donor Donor { get; set; } = null!;
}
