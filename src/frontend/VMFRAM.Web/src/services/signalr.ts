import * as signalR from '@microsoft/signalr';

let connection: signalR.HubConnection | null = null;

const getHubUrl = () => {
  if (typeof window !== 'undefined' && window.location.port === '5173') {
    return `http://${window.location.hostname}:5055/hubs/dashboard`;
  }
  return '/hubs/dashboard';
};

export const getSignalRConnection = () => {
  if (!connection) {
    connection = new signalR.HubConnectionBuilder()
      .withUrl(getHubUrl(), {
        skipNegotiation: false,
        transport: signalR.HttpTransportType.WebSockets | signalR.HttpTransportType.LongPolling,
        accessTokenFactory: () => localStorage.getItem('vmfram_token') || '',
      })
      .withAutomaticReconnect()
      .configureLogging(signalR.LogLevel.Warning)
      .build();

    connection.onreconnected(async () => {
      try {
        await connection?.invoke('JoinDashboardGroup');
      } catch (err) {
        console.warn('Failed to re-join DashboardClients group after reconnect:', err);
      }
    });
  }
  return connection;
};

export const startSignalR = async (onConnected?: () => void) => {
  const conn = getSignalRConnection();
  if (conn.state === signalR.HubConnectionState.Disconnected) {
    try {
      await conn.start();
      await conn.invoke('JoinDashboardGroup');
      if (onConnected) onConnected();
    } catch (err) {
      console.warn('SignalR connection failed, will retry automatically:', err);
    }
  }
};
