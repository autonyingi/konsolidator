'use client';

import React, { useState } from 'react';
import ZestSidekickMenu from 'jattac.libs.web.zest-sidekick-menu';
import ZestButton from 'jattac.libs.web.zest-button';
import { useTheme } from '../ThemeProvider';

export function DashboardShell({ children, onNavigate }: { children: React.ReactNode, onNavigate?: (id: string) => void }) {
  const { theme, toggleTheme } = useTheme();

  const menuItems = [
    { label: 'System Overview', id: 'overview', searchTerms: 'overview dashboard', icon: null, onClick: () => onNavigate?.('overview') },
    { label: 'Data Migration', id: 'jobs', searchTerms: 'migration upload', icon: null, onClick: () => onNavigate?.('jobs') },
    { label: 'Audit History', id: 'history', searchTerms: 'history logs audit', icon: null, onClick: () => onNavigate?.('history') },
    { label: 'Configuration', id: 'settings', searchTerms: 'settings configuration', icon: null, onClick: () => onNavigate?.('settings') },
  ];

  return (
    <div style={{ display: 'flex', minHeight: '100vh', background: 'var(--background)' }}>
      <ZestSidekickMenu 
        items={menuItems}
        headerContent={
          <div style={{ padding: '1.5rem', borderBottom: '1px solid var(--border)' }}>
            <h1 style={{ fontSize: '1.1rem', fontWeight: 700, margin: 0, textTransform: 'uppercase', letterSpacing: '0.05em', color: 'var(--primary)' }}>
              Konsolidator
            </h1>
            <div style={{ fontSize: '0.7rem', color: 'var(--muted-foreground)', marginTop: '0.25rem' }}>Enterprise Data Management</div>
          </div>
        }
        footerContent={
          <div style={{ padding: '1rem', borderTop: '1px solid var(--border)' }}>
            <ZestButton 
              onClick={toggleTheme}
              zest={{ buttonStyle: 'text', visualOptions: { stretch: true } }}
            >
              {theme === 'light' ? 'Switch to Dark Mode' : 'Switch to Light Mode'}
            </ZestButton>
          </div>
        }
      />

      <div style={{ flex: 1, display: 'flex', flexDirection: 'column', paddingLeft: '3.5rem', paddingTop: '0.75rem' }}>
        <main className="animate-fade-in" style={{ flex: 1 }}>
          {children}
        </main>
      </div>
    </div>
  );
}
