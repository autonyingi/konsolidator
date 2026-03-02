'use client';

import React, { useState } from 'react';
import { DashboardShell } from "./components/DashboardShell";
import { MigrationView } from "./components/MigrationView";
import { HistoryView } from "./components/HistoryView";
import ZestButton from "jattac.libs.web.zest-button";

export default function Home() {
  const [activeView, setActiveView] = useState('overview');

  const renderContent = () => {
    switch (activeView) {
      case 'overview':
        return (
          <div style={{ maxWidth: '1000px' }}>
            <h2 style={{ fontSize: '1.75rem', marginBottom: '0.75rem', fontWeight: 700 }}>System Overview</h2>
            <p style={{ color: 'var(--muted-foreground)', fontSize: '1rem', marginBottom: '2.5rem' }}>
              Data migration and synchronization status for Konsolidator Enterprise.
            </p>

            <div style={{ 
              display: 'grid', 
              gridTemplateColumns: 'repeat(auto-fit, minmax(300px, 1fr))', 
              gap: '1.5rem',
              marginBottom: '3rem' 
            }}>
              <div style={{ 
                padding: '2rem', 
                borderRadius: 'var(--radius)', 
                background: 'var(--card)',
                border: '1px solid var(--border)',
                boxShadow: '0 1px 3px 0 rgb(0 0 0 / 0.1)'
              }}>
                <h3 style={{ marginBottom: '0.75rem', fontSize: '1.1rem', fontWeight: 600 }}>Execute New Migration</h3>
                <p style={{ fontSize: '0.9rem', color: 'var(--muted-foreground)', marginBottom: '1.5rem', lineHeight: 1.6 }}>
                  Initialize a new data ingestion and transformation process from local file systems or network directories.
                </p>
                <ZestButton zest={{ semanticType: 'upload' }} onClick={() => setActiveView('jobs')}>Initialize Process</ZestButton>
              </div>

              <div style={{ 
                padding: '2rem', 
                borderRadius: 'var(--radius)', 
                background: 'var(--card)',
                border: '1px solid var(--border)',
                boxShadow: '0 1px 3px 0 rgb(0 0 0 / 0.1)'
              }}>
                <h3 style={{ marginBottom: '0.75rem', fontSize: '1.1rem', fontWeight: 600 }}>Access Audit History</h3>
                <p style={{ fontSize: '0.9rem', color: 'var(--muted-foreground)', marginBottom: '1.5rem', lineHeight: 1.6 }}>
                  Review comprehensive audit logs, record transformation summaries, and historical job execution data.
                </p>
                <ZestButton zest={{ semanticType: 'details' }} onClick={() => setActiveView('history')}>View Audit Logs</ZestButton>
              </div>
            </div>

            <div style={{ 
              padding: '2.5rem', 
              borderRadius: 'var(--radius)', 
              background: 'var(--muted)',
              border: '1px solid var(--border)',
              display: 'flex',
              flexDirection: 'column',
              alignItems: 'center',
              textAlign: 'center'
            }}>
              <h2 style={{ marginBottom: '0.75rem', fontSize: '1.5rem', fontWeight: 700, color: 'var(--foreground)' }}>Operational Integrity</h2>
              <p style={{ color: 'var(--muted-foreground)', fontSize: '1rem', maxWidth: '600px' }}>
                All background processes are functioning within expected parameters. Data validation and integrity checks are currently active across all integrated API endpoints.
              </p>
            </div>
          </div>
        );
      case 'jobs':
        return <MigrationView />;
      case 'history':
        return <HistoryView />;
      default:
        return <div>Resource not available.</div>;
    }
  };

  return (
    <DashboardShell onNavigate={setActiveView}>
      {renderContent()}
    </DashboardShell>
  );
}
