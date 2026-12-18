using Microsoft.AspNetCore.Mvc;

namespace Marginalia.Api.Authorization;

/// <summary>
/// Enforces the configured access-code gate without requiring sign-in in anonymous mode.
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
public sealed class AccessCodeAuthorizationAttribute() : TypeFilterAttribute(typeof(AccessCodeAuthorizationFilter));
