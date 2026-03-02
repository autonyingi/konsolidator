'use client';

import React from 'react';
import ResponsiveTable, { ColumnDefinition } from 'jattac.libs.web.responsive-table';
import OverflowMenu from 'jattac.libs.web.overflow-menu';

interface JobData {
  id: number;
  file: string;
  status: string;
  records: number;
  date: string;
}

export function HistoryView() {
  const data: JobData[] = [
    { id: 1, file: 'tabula-KRA_Report_1772459214940.csv', status: 'Completed', records: 269, date: '2026-03-02' },
    { id: 2, file: 'custom_import_v2.csv', status: 'Completed', records: 142, date: '2026-03-01' },
    { id: 3, file: 'daily_sync_0301.csv', status: 'Failed', records: 0, date: '2026-03-01' },
    { id: 4, file: 'test_batch_2.csv', status: 'Completed', records: 269, date: '2026-03-02' },
  ];

  const columns: ColumnDefinition<JobData>[] = [
    { 
      displayLabel: 'Source Identifier', 
      cellRenderer: (row) => <span style={{ fontWeight: 600 }}>{row.file}</span>,
      dataKey: 'file'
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
          background: row.status === 'Completed' ? 'rgba(34, 197, 94, 0.1)' : 'rgba(239, 68, 68, 0.1)',
          color: row.status === 'Completed' ? 'var(--success)' : 'var(--error)',
          border: `1px solid ${row.status === 'Completed' ? 'var(--success)' : 'var(--error)'}`
        }}>
          {row.status}
        </span>
      ),
      dataKey: 'status'
    },
    { displayLabel: 'Record Count', cellRenderer: (row) => row.records, dataKey: 'records' },
    { displayLabel: 'Timestamp', cellRenderer: (row) => row.date, dataKey: 'date' },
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
        boxShadow: '0 1px 2px 0 rgb(0 0 0 / 0.05)'
      }}>
        <ResponsiveTable 
          columnDefinitions={columns}
          data={data}
        />
      </div>
    </div>
  );
}
