using LicenseChain;

var client = new LicenseChainClient("test-api-key");

try
{
    await client.ActivateDeviceAsync(" ");
    throw new Exception("expected empty license key to fail");
}
catch (ArgumentException ex) when (ex.Message.Contains("license_key"))
{
}

try
{
    await client.DeactivateDeviceAsync("KEY-1", " ");
    throw new Exception("expected empty activation token to fail");
}
catch (ArgumentException ex) when (ex.Message.Contains("activation_token"))
{
}

Console.WriteLine("activation helpers: ok");
