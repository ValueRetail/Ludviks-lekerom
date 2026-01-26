/**
 * MCP Client for Web UI - Connects to MCP Bridge via HTTP/SSE
 * Implements server-side MCP client for Next.js
 */

export interface ToolDefinition {
  name: string;
  description: string;
  inputSchema: any;
}

export interface ToolResult {
  content: any[];
}

export class McpClient {
  private bridgeUrl: string;
  private tools: ToolDefinition[] = [];
  private eventSource?: EventSource;

  constructor(bridgeUrl: string = 'http://localhost:5004') {
    this.bridgeUrl = bridgeUrl;
  }

  /**
   * Connect to MCP server and discover available tools
   */
  async connect(): Promise<void> {
    try {
      console.log('Connecting to MCP server at:', this.bridgeUrl);
      await this.discoverTools();
      console.log('MCP client connected, discovered', this.tools.length, 'tools');
    } catch (error) {
      console.error('Failed to connect to MCP server:', error);
      throw error;
    }
  }

  /**
   * Discover available tools from MCP server
   */
  async discoverTools(): Promise<ToolDefinition[]> {
    const response = await fetch(`${this.bridgeUrl}/mcp/tools`);
    if (!response.ok) {
      throw new Error(`Failed to fetch tools: ${response.statusText}`);
    }

    const data = await response.json();
    this.tools = data.tools || [];
    return this.tools;
  }

  /**
   * Get cached tool definitions
   */
  getTools(): ToolDefinition[] {
    return this.tools;
  }

  /**
   * Execute a tool with given arguments
   */
  async executeTool(toolName: string, args: any): Promise<ToolResult> {
    console.log('Executing tool:', toolName, 'with args:', args);

    const response = await fetch(`${this.bridgeUrl}/mcp/tools/${toolName}/call`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify({ arguments: args }),
    });

    if (!response.ok) {
      throw new Error(`Tool execution failed: ${response.statusText}`);
    }

    const data = await response.json();
    return data.result;
  }

  /**
   * Subscribe to MCP server events (SSE)
   */
  subscribeToEvents(onMessage: (event: MessageEvent) => void): void {
    if (this.eventSource) {
      this.eventSource.close();
    }

    this.eventSource = new EventSource(`${this.bridgeUrl}/mcp/events`);
    this.eventSource.onmessage = onMessage;
    this.eventSource.onerror = (error) => {
      console.error('MCP event stream error:', error);
    };
  }

  /**
   * Close connections
   */
  disconnect(): void {
    if (this.eventSource) {
      this.eventSource.close();
      this.eventSource = undefined;
    }
  }
}

// Singleton instance for the app
let mcpClientInstance: McpClient | null = null;

export function getMcpClient(): McpClient {
  if (!mcpClientInstance) {
    mcpClientInstance = new McpClient(process.env.MCP_BRIDGE_URL);
  }
  return mcpClientInstance;
}