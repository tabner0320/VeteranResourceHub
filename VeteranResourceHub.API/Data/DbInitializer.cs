using VeteranResourceHub.API.Models;

namespace VeteranResourceHub.API.Data;

public static class DbInitializer
{
    public static void Seed(ValorVaultDbContext context)
    {
        // Prevent duplicate seed data.
        if (context.VeteranResources.Any())
        {
            return;
        }

        var resources = new List<VeteranResource>
        {
            new VeteranResource
            {
                Title = "Benefits",
                Description =
                    "Find information and resources related to veteran benefits and services.",
                Details =
                    "Explore information about disability compensation, pensions, VA benefits, claims assistance, and other veteran services.",
                Links = new List<ResourceLink>
                {
                    new ResourceLink
                    {
                        Name = "VA Benefits",
                        Url = "https://www.va.gov/benefits/"
                    },
                    new ResourceLink
                    {
                        Name = "Disability Compensation",
                        Url = "https://www.va.gov/disability/"
                    },
                    new ResourceLink
                    {
                        Name = "File a VA Disability Claim",
                        Url = "https://www.va.gov/disability/file-disability-claim-form-21-526ez/"
                    }
                }
            },

            new VeteranResource
            {
                Title = "Education",
                Description =
                    "Explore education, training, certifications, and career-development opportunities for veterans and their families.",
                Details =
                    "Learn about education benefits, GI Bill programs, scholarships, certifications, technical training, and other learning opportunities.",
                Links = new List<ResourceLink>
                {
                    new ResourceLink
                    {
                        Name = "VA Education and Training",
                        Url = "https://www.va.gov/education/"
                    },
                    new ResourceLink
                    {
                        Name = "GI Bill Benefits",
                        Url = "https://www.va.gov/education/about-gi-bill-benefits/"
                    },
                    new ResourceLink
                    {
                        Name = "Compare GI Bill Benefits",
                        Url = "https://www.va.gov/education/gi-bill-comparison-tool/"
                    }
                }
            },

            new VeteranResource
            {
                Title = "Employment",
                Description =
                    "Discover career resources and opportunities for veterans transitioning into civilian employment.",
                Details =
                    "Explore career-development resources, job-search assistance, resume support, apprenticeships, and veteran-friendly employment opportunities.",
                Links = new List<ResourceLink>
                {
                    new ResourceLink
                    {
                        Name = "VA Veteran Readiness and Employment",
                        Url = "https://www.va.gov/careers-employment/vocational-rehabilitation/"
                    },
                    new ResourceLink
                    {
                        Name = "VA Careers and Employment",
                        Url = "https://www.va.gov/careers-employment/"
                    },
                    new ResourceLink
                    {
                        Name = "USAJOBS Veterans",
                        Url = "https://help.usajobs.gov/working-in-government/unique-hiring-paths/veterans"
                    }
                }
            },

            new VeteranResource
            {
                Title = "Healthcare",
                Description =
                    "Explore healthcare information, programs, and services available to veterans and their families.",
                Details =
                    "Find information about healthcare programs, medical services, eligibility, wellness resources, and other veteran healthcare services.",
                Links = new List<ResourceLink>
                {
                    new ResourceLink
                    {
                        Name = "VA Health Care",
                        Url = "https://www.va.gov/health-care/"
                    },
                    new ResourceLink
                    {
                        Name = "Apply for VA Health Care",
                        Url = "https://www.va.gov/health-care/how-to-apply/"
                    },
                    new ResourceLink
                    {
                        Name = "VA Health Care Eligibility",
                        Url = "https://www.va.gov/health-care/eligibility/"
                    }
                }
            },

            new VeteranResource
            {
                Title = "Housing",
                Description =
                    "Find housing assistance, homeownership information, and resources designed to support veterans.",
                Details =
                    "Explore housing assistance, VA home loan information, homelessness prevention programs, and other housing resources.",
                Links = new List<ResourceLink>
                {
                    new ResourceLink
                    {
                        Name = "VA Home Loans",
                        Url = "https://www.va.gov/housing-assistance/home-loans/"
                    },
                    new ResourceLink
                    {
                        Name = "VA Housing Assistance",
                        Url = "https://www.va.gov/housing-assistance/"
                    },
                    new ResourceLink
                    {
                        Name = "VA Homeless Programs",
                        Url = "https://www.va.gov/homeless/"
                    }
                }
            },

            new VeteranResource
            {
                Title = "Community Support",
                Description =
                    "Connect with organizations, programs, and community resources that support veterans and military families.",
                Details =
                    "Discover veteran organizations, community programs, family resources, peer support, and local support services.",
                Links = new List<ResourceLink>
                {
                    new ResourceLink
                    {
                        Name = "VA Resources and Support",
                        Url = "https://www.va.gov/resources/"
                    },
                    new ResourceLink
                    {
                        Name = "Find VA Locations",
                        Url = "https://www.va.gov/find-locations/"
                    },
                    new ResourceLink
                    {
                        Name = "Veterans Service Organizations",
                        Url = "https://www.va.gov/vso/"
                    }
                }
            }
        };

        context.VeteranResources.AddRange(resources);
        context.SaveChanges();
    }
}