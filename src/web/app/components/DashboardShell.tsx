'use client';

import React, { useState } from 'react';
import ZestSidekickMenu from 'jattac.libs.web.zest-sidekick-menu';
import ZestButton from 'jattac.libs.web.zest-button';
import { useTheme } from '../ThemeProvider';

export function DashboardShell({ children, onNavigate }: { children: React.ReactNode, onNavigate?: (id: string) => void }) {
  const { theme, toggleTheme } = useTheme();

  const menuItems = [
    { label: 'Data Submission', id: 'data-submission', searchTerms: 'submission upload query', icon: null, onClick: () => onNavigate?.('data-submission') },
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
          </div>
        }
        footerContent={null}
      />

      <div style={{ flex: 1, display: 'flex', flexDirection: 'column', paddingLeft: '3.5rem', paddingTop: '0.75rem' }}>
        <main className="animate-fade-in" style={{ flex: 1 }}>
          {children}
        </main>
      </div>
    </div>
  );
}
