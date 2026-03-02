'use client';

import React, { useEffect, useState } from 'react';
import ResponsiveTable, { ColumnDefinition } from 'jattac.libs.web.responsive-table';
import OverflowMenu from 'jattac.libs.web.overflow-menu';
import { getApiBaseUrl } from '../utils/ApiConfig';

interface JobData {
  id: number;
  sourceFile: string;
  status: string;
  totalRecords: number;
  createdAt: string;
}

export function HistoryView() {
  const [data, setData] = useState<JobData[]>([]);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    const fetchHistory = async () => {
      try {
        const response = await fetch(`${getApiBaseUrl()}/audit/history`);
        if (response.ok) {
          const jobs = await response.json();
          setData(jobs);
        }
      } catch (error) {
        console.error('Failed to fetch history:', error);
      } finally {
        setIsLoading(false);
      }
    };

    fetchHistory();
  }, []);

  const columns: ColumnDefinition<JobData>[] = [
    { 
      displayLabel: 'Source Identifier', 
      cellRenderer: (row) => <span style={{ fontWeight: 600 }}>{row.sourceFile}</span>,
      dataKey: 'sourceFile'
    },
    { 
      displayLabel: 'Execution Status', 
      cellRenderer: (row) => (
        <span style={{ 
          padding: '0.25rem 0.75rem', 
          borderRadius: '4px', 
          fontSize: '0.75rem',
          fontWeight: 700,
          textTransform: 'uppercase',
          background: row.status.includes('Completed') ? 'rgba(34, 197, 94, 0.1)' : 'rgba(239, 68, 68, 0.1)',
          color: row.status.includes('Completed') ? 'var(--success)' : 'var(--error)',
          border: `1px solid ${row.status.includes('Completed') ? 'var(--success)' : 'var(--error)'}`
        }}>
          {row.status}
        </span>
      ),
      dataKey: 'status'
    },
    { displayLabel: 'Record Count', cellRenderer: (row) => row.totalRecords, dataKey: 'totalRecords' },
    { displayLabel: 'Timestamp', cellRenderer: (row) => new Date(row.createdAt).toLocaleString(), dataKey: 'createdAt' },
    {
      displayLabel: 'Actions',
      cellRenderer: () => (
        <OverflowMenu 
          items={[
            { content: 'View Detailed Logs', onClick: () => alert('Accessing system logs...') },
            { content: 'Re-run Execution', onClick: () => alert('Initializing re-run sequence...') },
            { content: 'Archive Record', onClick: () => alert('Moving to archive...') },
          ]}
        />
      ),
      columnId: 'actions'
    }
  ];

  return (
    <div className="animate-fade-in">
      <h2 style={{ fontSize: '1.75rem', marginBottom: '1.5rem', fontWeight: 700 }}>Audit History</h2>
      <div style={{ 
        background: 'var(--card)', 
        borderRadius: 'var(--radius)', 
        border: '1px solid var(--border)',
        overflow: 'hidden',
        boxShadow: '0 1px 2px 0 rgb(0 0 0 / 0.05)',
        minHeight: '200px'
      }}>
        {isLoading ? (
          <div style={{ padding: '2rem', textAlign: 'center', color: 'var(--muted-foreground)' }}>
            Loading historical data...
          </div>
        ) : (
          <ResponsiveTable 
            columnDefinitions={columns}
            data={data}
          />
        )}
      </div>
    </div>
  );
}
