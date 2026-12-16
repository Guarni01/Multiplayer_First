using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.UI;
public class SessionHost : MonoBehaviour
{
    public Image ConnectedImage;
    public void StartConnectionAsHost()
    {
        StartHost();

    }
    public void JoinConnectionByCode(string joinCode)
    {
        //JoinByCode(joinCode);
        FindAndJoin();
    }
    public async Task StartHost()
    {
        await UnityServices.InitializeAsync();
        if (!AuthenticationService.Instance.IsSignedIn)
            await AuthenticationService.Instance.SignInAnonymouslyAsync();

        var options = new SessionOptions
        {
            MaxPlayers = 2,
            IsPrivate = false          // importante se vuoi che sia trovabile con la query
        }.WithRelayNetwork();

        var session = await MultiplayerService.Instance.CreateSessionAsync(options);

        Debug.Log($"Sessione creata! ID: {session.Id}");
        Debug.Log($"JOIN CODE da dare al client: {session.Code}");
        ConnectedImage.color = Color.green;
    }
    public async Task JoinByCode(string joinCode)
    {
        await UnityServices.InitializeAsync();
        if (!AuthenticationService.Instance.IsSignedIn)
            await AuthenticationService.Instance.SignInAnonymouslyAsync();

        try
        {
            var session = await MultiplayerService.Instance.JoinSessionByCodeAsync(joinCode);
            Debug.Log($"Entrato nella sessione {session.Id}");
            ConnectedImage.color = Color.green;

        }
        catch (SessionException e)
        {
            Debug.LogError($"Errore join: {e.Error}");
        }
    }
    public async Task FindAndJoin()
    {
        await UnityServices.InitializeAsync();
        if (!AuthenticationService.Instance.IsSignedIn)
            await AuthenticationService.Instance.SignInAnonymouslyAsync();

        try
        {
            var queryOptions = new QuerySessionsOptions
            {
                Count = 10          // quanti risultati massimi
            };

            var results = await MultiplayerService.Instance.QuerySessionsAsync(queryOptions);

            if (results.Sessions == null || results.Sessions.Count == 0)
            {
                Debug.Log("Nessuna sessione pubblica disponibile");
                return;
            }

            // prende la prima disponibile
            var sessionInfo = results.Sessions[0];
            var session = await MultiplayerService.Instance.JoinSessionByIdAsync(sessionInfo.Id);

            Debug.Log($"Entrato automaticamente nella sessione {session.Id}");
            ConnectedImage.color = Color.green;
        }
        catch (SessionException e)
        {
            Debug.LogError($"Errore query/join: {e.Error}");
        }
    }
}
