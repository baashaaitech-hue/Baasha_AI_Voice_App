import { Injectable, OnDestroy } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { Subject } from 'rxjs';
import { ParseProgress } from '../../shared/models/upload.model';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class SignalRService implements OnDestroy {
  private connection: signalR.HubConnection | null = null;
  private parseProgress$ = new Subject<ParseProgress>();

  readonly parseProgress = this.parseProgress$.asObservable();

  async connect(): Promise<void> {
    if (this.connection?.state === signalR.HubConnectionState.Connected) return;

    this.connection = new signalR.HubConnectionBuilder()
      .withUrl(`${environment.wsUrl}/hubs/parse-progress`, {
        accessTokenFactory: () => localStorage.getItem('access_token') ?? '',
      })
      .withAutomaticReconnect()
      .configureLogging(signalR.LogLevel.Warning)
      .build();

    this.connection.on('ParseProgress', (data: ParseProgress) => {
      this.parseProgress$.next(data);
    });

    await this.connection.start();
  }

  async joinJob(jobId: string): Promise<void> {
    await this.ensureConnected();
    await this.connection!.invoke('JoinJob', jobId);
  }

  async leaveJob(jobId: string): Promise<void> {
    if (this.connection?.state !== signalR.HubConnectionState.Connected) return;
    await this.connection.invoke('LeaveJob', jobId);
  }

  async disconnect(): Promise<void> {
    await this.connection?.stop();
    this.connection = null;
  }

  ngOnDestroy(): void {
    this.disconnect();
    this.parseProgress$.complete();
  }

  private async ensureConnected(): Promise<void> {
    if (this.connection?.state !== signalR.HubConnectionState.Connected) {
      await this.connect();
    }
  }
}
