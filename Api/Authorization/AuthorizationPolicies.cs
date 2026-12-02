namespace Api.Authorization;

public static class AuthorizationPolicies
{
    public const string RegistrarOnly = "RegistrarOnly";
    public const string AdmissionOwnerOrRegistrar = "AdmissionOwnerOrRegistrar";
}