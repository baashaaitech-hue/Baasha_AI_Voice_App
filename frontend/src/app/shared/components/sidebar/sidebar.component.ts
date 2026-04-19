import { Component, Input, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';

interface NavItem {
  label: string;
  icon: string;
  route: string;
  roles: string[];
}

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive],
  templateUrl: './sidebar.component.html',
  styleUrls: ['./sidebar.component.scss'],
})
export class SidebarComponent {
  @Input() collapsed = false;
  private auth = inject(AuthService);

  readonly user = this.auth.currentUser;

  readonly navItems: NavItem[] = [
    { label: 'Dashboard', icon: '📊', route: '/dashboard', roles: ['SuperAdmin', 'ClientAdmin', 'User'] },
    { label: 'Clients', icon: '🏢', route: '/admin/clients', roles: ['SuperAdmin'] },
    { label: 'Plans', icon: '💳', route: '/admin/plans', roles: ['SuperAdmin'] },
    { label: 'Users', icon: '👤', route: '/admin/users', roles: ['SuperAdmin'] },
    { label: 'Calls', icon: '📞', route: '/calls', roles: ['ClientAdmin', 'User'] },
    { label: 'Leads', icon: '👥', route: '/leads', roles: ['ClientAdmin', 'User'] },
    { label: 'Upload', icon: '📤', route: '/upload', roles: ['ClientAdmin', 'User'] },
    { label: 'Users', icon: '👤', route: '/users', roles: ['ClientAdmin'] },
    { label: 'Scripts', icon: '📝', route: '/scripts', roles: ['ClientAdmin'] },
    { label: 'Knowledge Base', icon: '📚', route: '/knowledge-base', roles: ['ClientAdmin'] },
    { label: 'Analytics', icon: '📈', route: '/analytics', roles: ['SuperAdmin', 'ClientAdmin'] },
    { label: 'Settings', icon: '⚙️', route: '/settings', roles: ['SuperAdmin', 'ClientAdmin'] },
  ];

  get visibleItems() {
    const role = this.user()?.role ?? '';
    return this.navItems.filter(item => item.roles.includes(role));
  }

  logout() { this.auth.logout(); }
}
