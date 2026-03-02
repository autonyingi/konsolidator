'use client';

import React, { useState, useRef } from 'react';
import ZestTextbox from 'jattac.libs.web.zest-textbox';
import ZestButton from 'jattac.libs.web.zest-button';
import { ZestResponsiveLayout } from 'jattac.libs.web.zest-responsive-layout';
import { getApiBaseUrl } from '../utils/ApiConfig';

export function MigrationView() {
  const [sourcePath, setSourcePath] = useState('');
  const [pattern, setPattern] = useState('*.csv');
  const [isProcessing, setIsProcessing] = useState(false);
  const [sidePaneVisible, setSidePaneVisible] = useState(false);
  const [apiResponse, setApiResponse] = useState<any>(null);
  const folderInputRef = useRef<HTMLInputElement>(null);

  const handleLaunch = async () => {
    if (!sourcePath) return;
    setIsProcessing(true);
    setSidePaneVisible(true);
    
    try {
      const response = await fetch(`${getApiBaseUrl()}/migration/execute`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ directoryPath: sourcePath, pattern: pattern })
      });

      if (response.ok) {
        const result = await response.json();
        setApiResponse(result);
      } else {
        const error = await response.text();
        alert(`Migration failed: ${error}`);
        setSidePaneVisible(false);
      }
    } catch (error) {
      console.error('Migration error:', error);
      alert('An error occurred during migration initialization.');
      setSidePaneVisible(false);
    } finally {
      setIsProcessing(false);
    }
  };

  const handleFolderSelect = (event: React.ChangeEvent<HTMLInputElement>) => {
    const files = event.target.files;
    if (files && files.length > 0) {
      const path = files[0].webkitRelativePath.split('/')[0] || files[0].name;
      setSourcePath(path);
    }
  };

  return (
    <ZestResponsiveLayout
      sidePane={{
        visible: sidePaneVisible,
        widthRems: 25,
        onClose: () => setSidePaneVisible(false),
        title: <span style={{ fontWeight: 700 }}>Job Execution Details</span>,
        pane: (
          <div style={{ padding: '1.5rem' }}>
            {isProcessing ? (
              <div className="animate-fade-in">
                <div style={{ height: '4px', background: 'var(--border)', borderRadius: '2px', width: '100%', marginBottom: '1.5rem', overflow: 'hidden' }}>
                  <div className="dopamine-gradient" style={{ height: '100%', width: '100%' }}></div>
                </div>
                <h4 style={{ marginBottom: '0.5rem', fontSize: '1rem' }}>Initializing Migration</h4>
                <p style={{ fontSize: '0.85rem', color: 'var(--muted-foreground)', lineHeight: 1.5 }}>
                  The server is scanning and preparing records from: <strong>{sourcePath}</strong>.
                </p>
              </div>
            ) : apiResponse ? (
              <div className="animate-fade-in" style={{ padding: '1rem 0' }}>
                <h3 style={{ fontSize: '1.1rem', fontWeight: 600, color: 'var(--success)' }}>Process Started Successfully</h3>
                <p style={{ color: 'var(--muted-foreground)', fontSize: '0.85rem', margin: '1rem 0 2rem 0', lineHeight: 1.5 }}>
                  {apiResponse.message} The transformation engine is processing the batch in the background. Check the Audit History for results.
                </p>
                <ZestButton zest={{ semanticType: 'confirm', visualOptions: { stretch: true } }} onClick={() => setSidePaneVisible(false)}>
                  Acknowledge
                </ZestButton>
              </div>
            ) : null}
          </div>
        )
      }}
      detailPane={
        <div style={{ padding: '2rem', maxWidth: '800px' }}>
          <h2 style={{ fontSize: '1.75rem', marginBottom: '0.5rem', fontWeight: 700 }}>Data Migration</h2>
          <p style={{ color: 'var(--muted-foreground)', fontSize: '0.95rem', marginBottom: '2rem' }}>
            Configure source parameters and initialize the record transformation engine.
          </p>

          <div style={{ 
            display: 'flex', 
            flexDirection: 'column', 
            gap: '2rem', 
            background: 'var(--card)', 
            padding: '2.5rem', 
            borderRadius: 'var(--radius)', 
            border: '1px solid var(--border)',
            boxShadow: '0 1px 2px 0 rgb(0 0 0 / 0.05)' 
          }}>
            <div>
              <label style={{ display: 'block', marginBottom: '0.75rem', fontWeight: 600, fontSize: '0.85rem', textTransform: 'uppercase', letterSpacing: '0.025em' }}>
                Source Directory
              </label>
              <div style={{ display: 'flex', gap: '1rem' }}>
                <div style={{ flex: 1 }}>
                  <ZestTextbox 
                    placeholder="Specify target directory"
                    value={sourcePath}
                    readOnly
                  />
                </div>
                <input
                  type="file"
                  ref={folderInputRef}
                  style={{ display: 'none' }}
                  onChange={handleFolderSelect}
                  {...({ webkitdirectory: "", directory: "" } as any)}
                />
                <ZestButton 
                  onClick={() => folderInputRef.current?.click()}
                  zest={{ buttonStyle: 'outline' }}
                >
                  Select Folder
                </ZestButton>
              </div>
            </div>

            <div>
              <label style={{ display: 'block', marginBottom: '0.75rem', fontWeight: 600, fontSize: '0.85rem', textTransform: 'uppercase', letterSpacing: '0.025em' }}>
                Search Pattern
              </label>
              <ZestTextbox 
                placeholder="e.g. *.csv"
                value={pattern}
                onChange={(e) => setPattern(e.target.value)}
                maxLength={50}
              />
            </div>

            <div style={{ marginTop: '1rem' }}>
              <ZestButton 
                zest={{ semanticType: 'upload' }}
                disabled={!sourcePath || isProcessing}
                onClick={handleLaunch}
                style={{ width: '100%', height: '3.25rem', fontSize: '1rem', fontWeight: 700 }}
              >
                Execute Migration
              </ZestButton>
            </div>
          </div>
        </div>
      }
    />
  );
}
